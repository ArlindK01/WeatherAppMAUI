namespace WeatherAppMAUI.Services;

public interface IOpenWeatherService
{
    Task<IEnumerable<WeatherAppMAUI.Models.WeatherForecast>> GetForecastAsync(string location, CancellationToken cancellationToken = default);

}
