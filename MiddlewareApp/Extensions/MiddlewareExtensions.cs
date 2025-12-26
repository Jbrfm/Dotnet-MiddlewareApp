using MiddlewareApp.Middleware;

namespace MiddlewareApp.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseCustomException(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionMiddleware>();

    public static IApplicationBuilder UseCustomLogging(this IApplicationBuilder app) =>
        app.UseMiddleware<LoggingMiddleware>();

    public static IApplicationBuilder UsePageCounter(this IApplicationBuilder app) =>
        app.UseMiddleware<PageCounterMiddleware>();

    public static IApplicationBuilder UseMonitoring(this IApplicationBuilder app) =>
        app.UseMiddleware<MonitoringMiddleware>();
}
