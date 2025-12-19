using Microsoft.Maui.Controls;
using WeatherAppMAUI.ViewModels;

namespace WeatherAppMAUI.Views;

public partial class WeatherDetailsPage : ContentPage
{
    public WeatherDetailsPage()
    {
        InitializeComponent();
        if (BindingContext is null)
            BindingContext = ((App)Application.Current).Services.GetService<WeatherDetailsViewModel>();
        Shell.SetNavBarIsVisible(this, false);
    }

    public WeatherDetailsPage(WeatherDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Shell.SetNavBarIsVisible(this, false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = (WeatherDetailsViewModel)BindingContext;
        await viewModel.LoadCommand.ExecuteAsync(null);
        if (!string.IsNullOrWhiteSpace(viewModel.ErrorMessage))
        {
            await DisplayAlert("City not found", viewModel.ErrorMessage, "OK");
            await Shell.Current.GoToAsync("//home");
        }
    }

    private async void OnBackClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("//home");
    }

    private async void OnWeeklyClicked(object sender, EventArgs args)
    {
        var viewModel = (WeatherDetailsViewModel)BindingContext;
        var cityName = viewModel.CityName ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cityName)) return;
        await Shell.Current.GoToAsync($"weather/weekly?city={Uri.EscapeDataString(cityName)}");
    }
}
