using CommunityToolkit.Mvvm.ComponentModel;

namespace WeatherAppMAUI.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private string? title;
}
