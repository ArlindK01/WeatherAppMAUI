using Microsoft.Maui.Controls;

namespace WeatherAppMAUI.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage()
    {
        InitializeComponent();
    }

    private async void BtnGetStarted_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }
}
