using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WeatherAppMAUI.Services;

namespace WeatherAppMAUI.ViewModels;

public class DailyForecastItem
{
    public string DayOfWeek { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TemperatureText { get; set; } = string.Empty;
    public string? Icon { get; set; }
}

public partial class WeeklyForecastViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IOpenWeatherService _weatherService;

    public WeeklyForecastViewModel(IOpenWeatherService weatherService)
    {
        _weatherService = weatherService;
        Title = "Weekly Forecast";
    }

    [ObservableProperty]
    private string? cityName;

    public ObservableCollection<DailyForecastItem> DailyForecast { get; } = new();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("city", out var value) && value is string city)
        {
            CityName = city;
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        DailyForecast.Clear();
        if (string.IsNullOrWhiteSpace(CityName)) return;
        var forecastItems = (await _weatherService.GetForecastAsync(CityName)).ToList();
        if (forecastItems.Count == 0) return;

        var startDate = DateTime.Today;
        for (int i = 0; i < 7; i++)
        {
            var dayDate = startDate.AddDays(i);
            var dayEntries = forecastItems.Where(forecast => forecast.Timestamp.Date == dayDate).ToList();
            if (dayEntries.Count == 0)
                continue;

            var targetTime = dayDate.AddHours(12);
            var bestEntry = dayEntries.OrderBy(x => Math.Abs((x.Timestamp - targetTime).TotalHours)).First();

            var dayName = dayDate.ToString("dddd");
            var temperatureCelsius = bestEntry.TemperatureC ?? 0;
            DailyForecast.Add(new DailyForecastItem
            {
                DayOfWeek = dayName,
                Description = bestEntry.Description ?? string.Empty,
                TemperatureText = $"{Math.Round(temperatureCelsius)}°C",
                Icon = bestEntry.Icon
            });
        }
    }
}
