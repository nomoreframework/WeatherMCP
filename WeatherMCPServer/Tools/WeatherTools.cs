using System.ComponentModel;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Server;
using Requests;
using Serilog;
namespace WeatherMCPServer.Tools;

public class WeatherTools
{
    private IWeatherService<IWeatherRespounce> weatherService;
    readonly ILogger logger;
    readonly string apiKey;
    public WeatherTools(IWeatherService<IWeatherRespounce> weatherService,ILogger logger, IConfiguration configuration)
    {
        this.weatherService = weatherService;
        this.logger = logger;
        apiKey = Environment.GetEnvironmentVariable("API_KEY") ?? configuration["OpenWeatherMap:ApiKey"] ?? throw new ArgumentException("Variable '$API_KEY' not found or empty.");
    }
    [McpServerTool]
    [Description("Get weather forecast for a specified location.")]
    public async Task<string> GetWeatherForecast([Description("Name of city")] string city)
    {
        var res = await weatherService.GetWeatherInfo(new GetWeatherForecastRequest(city, apiKey));
        logger.Information(res.JsonString);
        return res.JsonString;
    }
    [McpServerTool]
    [Description("Get weather for current time for a specified location.")]
    public async Task<string> GetCurrentWeather([Description("Name of city")] string city)
    {
        var res = await weatherService.GetWeatherInfo(new GetCurrentWeatherRequest(city, apiKey));
        logger.Information(res.JsonString);
        return res.JsonString;
    }
}
