using Microsoft.AspNetCore.Http;
using MiddlewareApp.Services;

namespace MiddlewareApp.Middleware;

public class PageCounterMiddleware
{
    private readonly RequestDelegate _next;

    public PageCounterMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IPageCounterService counter)
    {
        counter.Increment(context.Request.Path);
        await _next(context);
    }
}
    