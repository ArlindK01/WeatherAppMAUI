using Microsoft.Maui.Controls;
using WeatherAppMAUI.ViewModels;

namespace WeatherAppMAUI.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        if (BindingContext is null)
            BindingContext = ((App)Application.Current).Services.GetService<MainViewModel>();
    }

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnSearchClicked(object sender, EventArgs args)
    {
        var viewModel = (MainViewModel)BindingContext;
        var cityName = viewModel.Query;
        if (string.IsNullOrWhiteSpace(cityName))
        {
            await DisplayAlert("Error", "Please enter a city name.", "OK");
            return;
        }

        await viewModel.SearchCommand.ExecuteAsync(null);
        if (!string.IsNullOrWhiteSpace(viewModel.ErrorMessage) || viewModel.CurrentWeather is null)
        {
            await DisplayAlert("City not found", "The specified city was not found. Please check the spelling and try again.", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"weather/details?city={Uri.EscapeDataString(cityName)}");
    }

    private void OnAddFavoriteClicked(object sender, EventArgs args)
    {
        var viewModel = (MainViewModel)BindingContext;
        viewModel.SaveFavoriteCommand.Execute(null);
    }

    private async void OnFavoriteSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (args.CurrentSelection?.FirstOrDefault() is not Models.FavoriteWeatherItem selectedItem)
            return;

        ((CollectionView)sender).SelectedItem = null;
        var cityName = selectedItem.City ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cityName)) return;
        await Shell.Current.GoToAsync($"weather/details?city={Uri.EscapeDataString(cityName)}");
    }
}
