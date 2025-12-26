using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace MiddlewareApp.Middleware;

public class MonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MonitoringMiddleware> _logger;

    public MonitoringMiddleware(RequestDelegate next, ILogger<MonitoringMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        await _next(context);

        sw.Stop();
        _logger.LogInformation($"[Metrics] {context.Request.Method} {context.Request.Path} " +
                               $"StatusCode: {context.Response.StatusCode} " +
                               $"Time: {sw.ElapsedMilliseconds}ms");
    }
}
