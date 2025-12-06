using Microsoft.AspNetCore.Mvc;

namespace Net8Aws.Controllers;

[ApiController]
[Route("[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult Hello() => Ok("Hello from Net8Aws");
}