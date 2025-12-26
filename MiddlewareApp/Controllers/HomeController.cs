using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiddlewareApp.Services;

namespace MiddlewareApp.Controllers;

[ApiController]
[Route("[controller]")]
public class HomeController : ControllerBase
{
    private readonly IPageCounterService _counter;

    public HomeController(IPageCounterService counter)
    {
        _counter = counter;
    }

    [HttpGet("hello")]
    [Authorize]
    [ResponseCache(Duration = 30)]
    public IActionResult Hello() => Ok("Hello MiddlewareApp with JWT!");

    [HttpGet("stats/{*path}")]
    [Authorize]
    public IActionResult Stats(string path)
    {
        return Ok(new { Path = "/" + path, Visits = _counter.GetCount("/" + path) });
    }

    [HttpGet("error")]
    [Authorize]
    public IActionResult Error() => throw new Exception("Test Exception!");

    [HttpGet("/health")]
    public IActionResult Health() => Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
}
