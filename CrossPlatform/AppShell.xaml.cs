namespace CrossPlatform
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("settings", typeof(SettingsPage));
            Routing.RegisterRoute("game", typeof(GamePage));
            Routing.RegisterRoute("main", typeof(MainPage));
        }
    }
}
