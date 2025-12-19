namespace WeatherAppMAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("weather/details", typeof(Views.WeatherDetailsPage));
            Routing.RegisterRoute("weather/weekly", typeof(Views.WeeklyForecastPage));
        }
    }
}
