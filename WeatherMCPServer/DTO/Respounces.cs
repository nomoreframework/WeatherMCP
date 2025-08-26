using System.Text.Json;

namespace Respounces;

public record BaseWeatherRespounce(string Json, string CityName) : IWeatherRespounce
{
    public string JsonString => Json;
    public string City => CityName;
}
public record GetCurrentWeatherRespounce : BaseWeatherRespounce, IWeatherRespounce
{
    public readonly double? TemperatureC;
    public GetCurrentWeatherRespounce(string JsonString, string City) : base(JsonString, City)
    {
        using var jdoc = JsonDocument.Parse(JsonString,new JsonDocumentOptions() { AllowTrailingCommas = true});

        TemperatureC = jdoc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();
        string description = jdoc.RootElement.GetProperty("weather")[0].GetProperty("description").GetString() ?? "Failed to extract Description";
    }

}
public record GetWeatherForecastResponse : BaseWeatherRespounce, IWeatherRespounce
{
    public readonly List<ForecastItem>? forecastItems = [];
    public GetWeatherForecastResponse(string JsonString, string City) : base(JsonString, City)
    {
        using var jdoc = JsonDocument.Parse(JsonString,new JsonDocumentOptions(){AllowTrailingCommas = true});
        var list = jdoc.RootElement.GetProperty("list");
        foreach (var item in list.EnumerateArray())
        {
            forecastItems.Add(new ForecastItem
            (
                item.GetProperty("dt_txt").GetString() ?? "Failed to extract Date",
                item.GetProperty("main").GetProperty("temp").GetDouble(),
                item.GetProperty("weather")[0].GetProperty("description").GetString() ?? "Failed to extract Description"
            ));
        }
    }
}
public sealed record ForecastItem(string Date, double TemperatureC, string Description);
public record GetWeatherErrorRespounce(string ErrorMessage) : IWeatherRespounce
{
    public string JsonString => ErrorMessage;
    public string City => "";
}

