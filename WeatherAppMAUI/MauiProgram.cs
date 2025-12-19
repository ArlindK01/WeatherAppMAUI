using Microsoft.Extensions.Logging;
using WeatherAppMAUI.Helpers;
using WeatherAppMAUI.Services;
using WeatherAppMAUI.ViewModels;
using WeatherAppMAUI.Views;

namespace WeatherAppMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton(sp => new OpenWeatherService(new HttpClient(), Constants.OpenWeatherApiKey));
            builder.Services.AddSingleton<IOpenWeatherService>(sp => sp.GetRequiredService<OpenWeatherService>());

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<WeatherDetailsViewModel>();
            builder.Services.AddTransient<WeatherDetailsPage>();
            builder.Services.AddTransient<WeeklyForecastViewModel>();
            builder.Services.AddTransient<WeeklyForecastPage>();
            builder.Services.AddTransient<WelcomePage>();

            var app = builder.Build();
            return app;
        }
    }
}
