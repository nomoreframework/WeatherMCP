using Microsoft.Extensions.Configuration;
using Respounces;
public class WeatherService : IWeatherService<IWeatherRespounce>
{
    private readonly HttpClient httpClient;
    public WeatherService(HttpClient client, IConfiguration configuration)
    {
        httpClient = client;
        client.BaseAddress = new Uri(configuration["OpenWeatherMap:BaseApiUrl"] ?? throw new ArgumentException("Config 'OpenWeatherMap:BaseApiUrl' was not fount or empty."));
    }
    public async Task<IWeatherRespounce> GetWeatherInfo(IWeatherRequest request)
    {
        var resp = await httpClient.GetAsync($"{request.Uri}");
        if (!resp.IsSuccessStatusCode)
            return new GetWeatherErrorRespounce(await resp.Content.ReadAsStringAsync());
        string content = await resp.Content.ReadAsStringAsync();
        return request.CreateWeatherRespounce(content);
    }
}