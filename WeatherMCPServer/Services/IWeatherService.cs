public interface IWeatherService<IWeatherRespounce>
{
    public Task<IWeatherRespounce> GetWeatherInfo(IWeatherRequest weatherRequest);
}