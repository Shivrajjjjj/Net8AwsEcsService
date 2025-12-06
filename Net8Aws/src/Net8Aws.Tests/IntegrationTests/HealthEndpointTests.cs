using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;

namespace Net8Aws.Tests.IntegrationTests;

public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory;

	public HealthEndpointTests(WebApplicationFactory<Program> factory)
	{
		_factory = factory;
	}

	[Fact]
	public async Task Health_returns_ok_status()
	{
		var client = _factory.CreateClient();
		var resp = await client.GetAsync("/health");
		resp.StatusCode.Should().Be(HttpStatusCode.OK);

		var json = await resp.Content.ReadAsStringAsync();
		using var doc = JsonDocument.Parse(json);
		doc.RootElement.GetProperty("status").GetString().Should().Be("ok");
	}
}