using Microsoft.Maui.Controls;
using WeatherAppMAUI.ViewModels;

namespace WeatherAppMAUI.Views;

public partial class WeeklyForecastPage : ContentPage
{
    public WeeklyForecastPage()
    {
        InitializeComponent();
        if (BindingContext is null)
            BindingContext = ((App)Application.Current).Services.GetService<WeeklyForecastViewModel>();
        Shell.SetNavBarIsVisible(this, false);
    }

    public WeeklyForecastPage(WeeklyForecastViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Shell.SetNavBarIsVisible(this, false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = (WeeklyForecastViewModel)BindingContext;
        viewModel.LoadCommand.Execute(null);
    }

    private async void OnBackClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }
}
