using Respounces;
public class WeatherService : IWeatherService<IWeatherRespounce>
{
    private readonly HttpClient httpClient;
    public WeatherService(HttpClient client) => httpClient = client;
    public async Task<IWeatherRespounce> GetWeatherInfo(IWeatherRequest request)
    {
        var resp = await httpClient.GetAsync($"{request.Uri}");
        if (!resp.IsSuccessStatusCode)
            return new GetWeatherErrorRespounce(await resp.Content.ReadAsStringAsync());
        string content = await resp.Content.ReadAsStringAsync();
        return request.CreateWeatherRespounce(content);
    }
}