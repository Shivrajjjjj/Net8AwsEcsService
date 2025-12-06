using Net8Aws.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Net8Aws.Tests.UnitTests;

public class HomeControllerTests
{
    [Fact]
    public void Hello_returns_ok_with_message()
    {
        var controller = new HomeController();
        var result = controller.Hello() as OkObjectResult;
        result.Should().NotBeNull();
        result!.Value.Should().Be("Hello from Net8Aws");
    }
}