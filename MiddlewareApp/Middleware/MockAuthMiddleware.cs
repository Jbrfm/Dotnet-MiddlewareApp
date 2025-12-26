using Microsoft.AspNetCore.Http;

namespace MiddlewareApp.Middleware;

public class MockAuthMiddleware
{
    private readonly RequestDelegate _next;

    public MockAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.ContainsKey("X-USER"))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized! Add header X-USER.");
            return;
        }

        await _next(context);
    }
}
