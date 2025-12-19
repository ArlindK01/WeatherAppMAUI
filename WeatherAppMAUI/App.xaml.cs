namespace WeatherAppMAUI
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; }

        public App(IServiceProvider services)
        {
            InitializeComponent();
            Services = services;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var shell = new AppShell();
            shell.CurrentItem = shell.FindByName<ShellContent>("Welcome");
            return new Window(shell);
        }
    }
}