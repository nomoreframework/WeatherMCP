internal class TestDataConstants
{
    internal static string GetCurentWeatherJson() =>
        """
        {
            "weather":[{"id":800,"main":"Clear","description":"clear sky","icon":"01d"}],
            "main":{"temp":25.11,"feels_like":24.64,"temp_min":24.43,"temp_max":26.81,"pressure":1018,"humidity":37,"sea_level":1018,"grnd_level":1007}
        }
        """;
    internal static string GetWeatherForecastJson() =>
        """
        {
            "list":[{"dt":1756134000,"main":{"temp":24.46,"feels_like":23.48,"temp_min":24.46,"temp_max":24.66,"pressure":1017},"weather":[{"id":800,"main":"Clear","description":"clear sky"}],"dt_txt":"2025-08-25 15:00:00"}],
        }
        """;
}