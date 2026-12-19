namespace CrossPlatform
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            bool darkMode = Preferences.Default.Get("DarkMode", false);
            if (darkMode)
            {
                Resources.MergedDictionaries.Add(new DarkTheme());
            }
        }

        private async void SettingsButton_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }

        private async void StartButton_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("game");
        }
    }
}
