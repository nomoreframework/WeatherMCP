using Respounces;

namespace Requests;

public record WeatherRequest(string CityName, string ApiKey) : IWeatherRequest
{
    public string Uri => $"weather?q={CityName}&appid={ApiKey}";
    public IWeatherRespounce CreateWeatherRespounce(string JsonContent) => new BaseWeatherRespounce(JsonContent, CityName);
}
public record GetCurrentWeatherRequest(string CityName, string ApiKey) : IWeatherRequest
{
    public string Uri => $"weather?q={CityName}&appid={ApiKey}&units=metric";
    public IWeatherRespounce CreateWeatherRespounce(string JsonString) => new GetCurrentWeatherRespounce(JsonString, CityName);
}
public class GetWeatherForecastRequest(string CityName, string ApiKey) : IWeatherRequest
{
    public string Uri => $"forecast?q={CityName}&appid={ApiKey}&units=metric";

    public IWeatherRespounce CreateWeatherRespounce(string JsonString) => new GetWeatherForecastResponse(JsonString, CityName);
}

