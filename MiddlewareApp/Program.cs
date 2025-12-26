using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MiddlewareApp.Auth;
using MiddlewareApp.Extensions;
using MiddlewareApp.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuration for JWT
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
builder.Services.AddSingleton(jwtSettings);

// Add services to the container.
builder.Services.AddSingleton<IPageCounterService, PageCounterService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddResponseCaching();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
    };
});

var app = builder.Build();

// Middleware Pipeline
app.UseCustomException();    // Exception Handling
app.UseCustomLogging();      // Logging
app.UseMonitoring();         // Monitoring / Metrics
app.UseHttpsRedirection();   // HTTPS
app.UseAuthentication();     // JWT Authentication
app.UseAuthorization();      // Authorization
app.UsePageCounter();        // Page Counter
app.UseResponseCaching();    // Response Caching


// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// Routing
app.MapControllers();

app.Run();
