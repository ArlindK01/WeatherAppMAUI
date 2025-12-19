using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;
using WeatherAppMAUI.Models;
using WeatherAppMAUI.Services;
using WeatherAppMAUI.Messages;

namespace WeatherAppMAUI.ViewModels;

public partial class WeatherDetailsViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IOpenWeatherService _weatherService;

    public WeatherDetailsViewModel(IOpenWeatherService weatherService)
    {
        _weatherService = weatherService;
        Title = "Weather Details";
    }

    [ObservableProperty]
    private string? cityName;

    [ObservableProperty]
    private string? weatherDescription;

    [ObservableProperty]
    private string? weatherIcon;

    [ObservableProperty]
    private string? humidityText;

    [ObservableProperty]
    private string? windText;

    [ObservableProperty]
    private string? temperatureText;

    [ObservableProperty]
    private bool isFavorite;

    [ObservableProperty]
    private string? errorMessage;

    public string FavoriteButtonText => IsFavorite ? "Remove From Favorites" : "Add To Favorites";

    partial void OnIsFavoriteChanged(bool value)
    {
        OnPropertyChanged(nameof(FavoriteButtonText));
    }

    public ObservableCollection<WeatherForecast> ForecastItems { get; } = new();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("city", out var value) && value is string city)
        {
            CityName = city;
            UpdateIsFavorite();
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(CityName)) return;
        try
        {
            var currentWeather = await (_weatherService as OpenWeatherService)!.GetCurrentRawAsync(CityName);
            if (currentWeather != null)
            {
                CityName = currentWeather.Name;
                WeatherDescription = currentWeather.Weather?.FirstOrDefault()?.Description;
                var iconCode = currentWeather.Weather?.FirstOrDefault()?.Icon;
                WeatherIcon = iconCode is null ? null : $"icon_{iconCode}";
                var temperature = currentWeather.Main?.Temp ?? 0;
                var humidityPercent = currentWeather.Main?.Humidity ?? 0;
                var windMetersPerSecond = currentWeather.Wind?.Speed ?? 0;
                var windKilometersPerHour = windMetersPerSecond * 3.6;
                temperatureText = Math.Round(temperature).ToString();
                humidityText = $"{humidityPercent}%";
                windText = $"{Math.Round(windKilometersPerHour)} km/h";
                OnPropertyChanged(nameof(TemperatureText));
                OnPropertyChanged(nameof(HumidityText));
                OnPropertyChanged(nameof(WindText));
            }
            else
            {
                ErrorMessage = "The specified city was not found.";
                return;
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "The specified city was not found.";
            return;
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected error occurred.";
            return;
        }

        UpdateIsFavorite();
        ForecastItems.Clear();
        try
        {
            var forecastItems = await _weatherService.GetForecastAsync(CityName);
            foreach (var forecast in forecastItems)
            {
                if (forecast.TemperatureC.HasValue)
                    forecast.TemperatureC = Math.Round(forecast.TemperatureC.Value);
                ForecastItems.Add(forecast);
            }
        }
        catch { }
    }

    private void UpdateIsFavorite()
    {
        var cityName = CityName;
        if (string.IsNullOrWhiteSpace(cityName))
        {
            IsFavorite = false;
            return;
        }
        var favoritesCommaSeparated = Preferences.Get("favorites", string.Empty);
        var favoritesSet = new HashSet<string>((favoritesCommaSeparated ?? string.Empty).Split('|', StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);
        IsFavorite = favoritesSet.Contains(cityName.Trim());
    }

    [RelayCommand]
    private void ToggleFavorite()
    {
        var cityName = CityName;
        if (string.IsNullOrWhiteSpace(cityName)) return;
        var favoritesCommaSeparated = Preferences.Get("favorites", string.Empty);
        var favoritesSet = new HashSet<string>((favoritesCommaSeparated ?? string.Empty).Split('|', StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);
        var cityNameTrimmed = cityName.Trim();
        if (!IsFavorite)
        {
            favoritesSet.Add(cityNameTrimmed);
        }
        else
        {
            var toRemoveEntry = favoritesSet.FirstOrDefault(c => string.Equals(c, cityNameTrimmed, StringComparison.OrdinalIgnoreCase));
            if (toRemoveEntry != null) favoritesSet.Remove(toRemoveEntry);
        }
        Preferences.Set("favorites", string.Join('|', favoritesSet));
        IsFavorite = favoritesSet.Contains(cityNameTrimmed);
        WeakReferenceMessenger.Default.Send(new FavoritesChangedMessage(cityNameTrimmed, IsFavorite));
    }
}
