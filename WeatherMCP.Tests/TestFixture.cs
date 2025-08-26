using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

public class TestFixture
{
    public IServiceProvider ServiceProvider { get; }
    public TestFixture()
    {
        var configFilePath = Environment.GetEnvironmentVariable("CONFIG_PATH") ??
            throw new ArgumentException("Environment $CONFIG_PATH was not found or empty.");

        var services = new ServiceCollection();

        var configuration = new ConfigurationBuilder()
        .AddJsonFile(configFilePath, optional: false, reloadOnChange: false)
        .Build();

        services.AddSingleton(new HttpClient()
        {
            BaseAddress = new Uri(configuration["OpenWeatherMap:BaseApiUrl"]
            ?? throw new ArgumentException("Config 'OpenWeatherMap:BaseApiUrl' was not found or emty."))
        });
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton(WeatherMCPServer.Helpers.LoggerConfigHelpers.FileLoggerConfiguration);
        services.AddSingleton<IWeatherService<IWeatherRespounce>, WeatherService>();
        services.AddSingleton<IFakeWeatherService, FakeWeatherService>();

        ServiceProvider = services.BuildServiceProvider();
    }
}
