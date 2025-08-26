public interface IWeatherRequest
{
    string Uri { get; }
    public IWeatherRespounce CreateWeatherRespounce(string JsonString);
}