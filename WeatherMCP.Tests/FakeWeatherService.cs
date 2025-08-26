using System.Net;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;

public interface IFakeWeatherService : IWeatherService<IWeatherRespounce>
{
    public void SetupFakeHTTPRespounce(HttpStatusCode statusCode, string content);
}
public class FakeWeatherService :IFakeWeatherService
{
    private readonly Mock<HttpMessageHandler> handleMock = new(MockBehavior.Loose);
    private readonly WeatherService weatherService;
    public FakeWeatherService(IConfiguration configuration)
    {
        var client = new HttpClient(handleMock.Object)
        { BaseAddress = new Uri($"http://{nameof(FakeWeatherService)}.com") };
        weatherService = new WeatherService(client,configuration);
    }
    public async Task<IWeatherRespounce> GetWeatherInfo(IWeatherRequest weatherRequest) => await weatherService.GetWeatherInfo(weatherRequest);
    public void SetupFakeHTTPRespounce(HttpStatusCode statusCode, string content)
    {
        handleMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content)
            });
    }
}