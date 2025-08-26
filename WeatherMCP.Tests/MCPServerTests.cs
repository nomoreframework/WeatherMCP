using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using WeatherMCPServer.Tools;

namespace WeatherMCP.Tests;

public class MCPWeatherTests : IClassFixture<TestFixture>
{
    private TestFixture _testFixture;
    private IWeatherService<IWeatherRespounce> _weatherService;
    IConfiguration configuration;
    ILogger _logger;

    private WeatherTools weatherTools { get; set; }
    public MCPWeatherTests(TestFixture testFixture)
    {
        _testFixture = testFixture;
        _logger = _testFixture.ServiceProvider.GetRequiredService<ILogger>();
        _weatherService = _testFixture.ServiceProvider.GetRequiredService<IWeatherService<IWeatherRespounce>>();
        configuration = testFixture.ServiceProvider.GetRequiredService<IConfiguration>();
        weatherTools = new WeatherTools(_weatherService, _logger, configuration);
    }
    [Fact]
    public async Task GetCurrentWeatherToolTest()
    {
        var res = await weatherTools.GetCurrentWeather("London");
        _logger.Information(res);
        Assert.Contains("London", res);
    }
    [Fact]
    public async Task GetWeatherForecastToolTest()
    {
        var res2 = await weatherTools.GetWeatherForecast("-");
        _logger.Information(res2);
        Assert.Contains("404", res2);
    }
}