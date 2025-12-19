using System.Net.Http.Json;
using System.Text.Json;
using WeatherAppMAUI.Helpers;
using WeatherAppMAUI.Models;

namespace WeatherAppMAUI.Services;

public class OpenWeatherService : IOpenWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OpenWeatherService(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _httpClient.BaseAddress = new Uri(Constants.OpenWeatherBaseUrl);
    }

    public async Task<IEnumerable<WeatherForecast>> GetForecastAsync(string location, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(location))
            return Array.Empty<WeatherForecast>();

        var requestUrl = $"/data/2.5/forecast?q={Uri.EscapeDataString(location)}&appid={_apiKey}&units=metric";
        using var responseStream = await _httpClient.GetStreamAsync(requestUrl, ct);
        using var jsonDocument = await JsonDocument.ParseAsync(responseStream, cancellationToken: ct);
        var forecasts = new List<WeatherForecast>();
        if (jsonDocument.RootElement.TryGetProperty("list", out var forecastArray))
        {
            foreach (var forecastElement in forecastArray.EnumerateArray())
            {
                var unixTimestamp = forecastElement.TryGetProperty("dt", out var dtProperty) ? dtProperty.GetInt64() : 0;
                double? temperatureCelsius = null;
                string? weatherDescription = null;
                string? weatherIconCode = null;
                if (forecastElement.TryGetProperty("main", out var mainProperty) && mainProperty.TryGetProperty("temp", out var tempProperty))
                    temperatureCelsius = tempProperty.GetDouble();
                if (forecastElement.TryGetProperty("weather", out var weatherArray))
                {
                    var firstWeather = weatherArray.EnumerateArray().FirstOrDefault();
                    if (firstWeather.ValueKind != JsonValueKind.Undefined)
                    {
                        if (firstWeather.TryGetProperty("description", out var descriptionProperty)) weatherDescription = descriptionProperty.GetString();
                        if (firstWeather.TryGetProperty("icon", out var iconProperty)) weatherIconCode = iconProperty.GetString();
                    }
                }

                var iconResource = weatherIconCode is null ? null : $"icon_{weatherIconCode}";
                forecasts.Add(new WeatherForecast
                {
                    Timestamp = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).LocalDateTime,
                    TemperatureC = temperatureCelsius,
                    Description = weatherDescription,
                    Icon = iconResource
                });
            }
        }
        return forecasts;
    }

    public async Task<Root?> GetCurrentRawAsync(string location, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(location))
            return null;
        var requestUrl = $"/data/2.5/weather?q={Uri.EscapeDataString(location)}&appid={_apiKey}&units=metric";
        return await _httpClient.GetFromJsonAsync<Root>(requestUrl, ct);
    }
}
