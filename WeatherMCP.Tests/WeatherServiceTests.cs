using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Requests;
using Respounces;

namespace WeatherMCP.Tests;

public class WeatherServiceTests : IClassFixture<TestFixture>
{
    private TestFixture _testFixture;
    private IFakeWeatherService _weatherService;
    IConfiguration configuration;
    string apiKey;
    public WeatherServiceTests(TestFixture testFixture)
    {
        _testFixture = testFixture;
        _weatherService = _testFixture.ServiceProvider.GetRequiredService<IFakeWeatherService>();
        configuration = testFixture.ServiceProvider.GetRequiredService<IConfiguration>();
        apiKey = Environment.GetEnvironmentVariable("API_KEY") ?? configuration["OpenWeatherMap:ApiKey"] ??
        throw new ArgumentException("Variable with key API_KEY was not fount or empty.");
    }
    [Fact]
    public async Task CommonWeatherForecastTest()
    {
        var city = "London";
        _weatherService.SetupFakeHTTPRespounce(HttpStatusCode.OK, TestDataConstants.GetWeatherForecastJson());
        var res = await _weatherService.GetWeatherInfo(new GetWeatherForecastRequest(city, apiKey));
        var weatherRespounce = Assert.IsType<GetWeatherForecastResponse>(res);
        Assert.Contains(city, res.City);
        Assert.NotNull(weatherRespounce?.forecastItems);
    }
    [Theory]
    [InlineData("paris", HttpStatusCode.OK)]
    public async Task CommonCurrentWeatherTest(string city, HttpStatusCode httpStatusCode)
    {
        _weatherService.SetupFakeHTTPRespounce(httpStatusCode, TestDataConstants.GetCurentWeatherJson());
        var res = await _weatherService.GetWeatherInfo(new GetCurrentWeatherRequest(city, apiKey));
            Assert.IsType<GetCurrentWeatherRespounce>(res);
    }
}
