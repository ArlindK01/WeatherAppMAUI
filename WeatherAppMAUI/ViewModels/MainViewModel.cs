using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;
using WeatherAppMAUI.Models;
using WeatherAppMAUI.Services;
using WeatherAppMAUI.Messages;

namespace WeatherAppMAUI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IOpenWeatherService _weatherService;

    public MainViewModel(IOpenWeatherService weatherService)
    {
        _weatherService = weatherService;
        Title = "Weather";
        LoadFavorites();
        WeakReferenceMessenger.Default.Register<FavoritesChangedMessage>(this, (_, message) =>
        {
            if (string.IsNullOrWhiteSpace(message.City)) return;
            if (message.IsAdded)
            {
                if (!Favorites.Contains(message.City))
                {
                    Favorites.Add(message.City);
                    PersistFavorites();
                }
            }
            else
            {
                var toRemoveEntry = Favorites.FirstOrDefault(city => string.Equals(city, message.City, StringComparison.OrdinalIgnoreCase));
                if (toRemoveEntry != null)
                {
                    Favorites.Remove(toRemoveEntry);
                    PersistFavorites();
                }
            }
            _ = RefreshFavoritesWeatherAsync();
        });
        _ = RefreshFavoritesWeatherAsync();
    }

    [ObservableProperty]
    private string? query;

    [ObservableProperty]
    private Root? currentWeather;

    [ObservableProperty]
    private string? errorMessage;

    public ObservableCollection<string> Favorites { get; } = new();

    public ObservableCollection<FavoriteWeatherItem> FavoriteWeathers { get; } = new();

    [ObservableProperty]
    private string? selectedFavorite;

    partial void OnSelectedFavoriteChanged(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            SelectFavoriteCommand.Execute(value);
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        ErrorMessage = null;
        CurrentWeather = null;
        if (string.IsNullOrWhiteSpace(Query))
        {
            ErrorMessage = "Please enter a city name.";
            return;
        }

        try
        {
            var weatherService = _weatherService as OpenWeatherService;
            var currentWeatherResult = await weatherService!.GetCurrentRawAsync(Query, default);
            if (currentWeatherResult == null)
            {
                ErrorMessage = "The specified city was not found.";
                return;
            }
            CurrentWeather = currentWeatherResult;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "The specified city was not found.";
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected error occurred while fetching weather data.";
        }
    }

    [RelayCommand]
    private void SaveFavorite()
    {
        if (string.IsNullOrWhiteSpace(query))
            return;
        if (!Favorites.Contains(query))
        {
            Favorites.Add(query);
            PersistFavorites();
            _ = RefreshFavoritesWeatherAsync();
        }
    }

    [RelayCommand]
    private async Task SelectFavorite(string? cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName)) return;
        Query = cityName;
        await SearchAsync();
    }

    private void LoadFavorites()
    {
        var favoritesCsv = Preferences.Get("favorites", string.Empty);
        if (string.IsNullOrWhiteSpace(favoritesCsv)) return;
        foreach (var cityName in favoritesCsv.Split('|'))
        {
            if (!string.IsNullOrWhiteSpace(cityName)) Favorites.Add(cityName);
        }
    }

    private void PersistFavorites()
    {
        var favoritesCsv = string.Join('|', Favorites);
        Preferences.Set("favorites", favoritesCsv);
    }

    private async Task RefreshFavoritesWeatherAsync()
    {
        FavoriteWeathers.Clear();
        if (Favorites.Count == 0) return;
        var weatherService = _weatherService as OpenWeatherService;
        foreach (var cityName in Favorites)
        {
            try
            {
                var currentWeather = await weatherService!.GetCurrentRawAsync(cityName);
                if (currentWeather is null) continue;
                var iconCode = currentWeather.Weather?.FirstOrDefault()?.Icon;
                var iconResource = iconCode is null ? null : $"icon_{iconCode}";
                var temperature = currentWeather.Main?.Temp ?? 0;
                FavoriteWeathers.Add(new FavoriteWeatherItem
                {
                    City = currentWeather.Name ?? cityName,
                    TemperatureText = $"{Math.Round(temperature)}°C",
                    Icon = iconResource
                });
            }
            catch { }
        }
    }
}
