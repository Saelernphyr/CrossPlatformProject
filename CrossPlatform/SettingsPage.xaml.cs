using Microsoft.Maui.Graphics.Text;

namespace CrossPlatform;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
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
		bool ballToggle = Preferences.Default.Get("CustomBallImage", false);
		bool powerUpToggle = Preferences.Default.Get("PowerUps", true);
		DarkModeToggle.IsToggled = darkMode;
		CustomBallToggle.IsToggled = ballToggle;
		PowerUpSwitch.IsToggled = powerUpToggle;
	}

    private async void UploadImageButton_Pressed(object sender, EventArgs e)
    {
		try
		{
			var result = await FilePicker.Default.PickAsync(new PickOptions
			{
				PickerTitle = "Select an image to upload",
				FileTypes = FilePickerFileType.Images
			});
			if (result == null) { return; }

			string destinationPath = Path.Combine(FileSystem.Current.AppDataDirectory, "ballImage.png");
			using Stream sourceStream = await result.OpenReadAsync();
			using FileStream destinationStream = File.Create(destinationPath);

			await sourceStream.CopyToAsync(destinationStream);

			UploadImageButton.Text = result.FileName;
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("Error", "Failed to upload image", "OK");
		}
    }

    private void SaveButton_Pressed(object sender, EventArgs e)
    {
		if (DarkModeToggle.IsToggled)
		{
			Resources.MergedDictionaries.Add(new DarkTheme());

		}
		else
		{
			Resources.MergedDictionaries.Add(new LightTheme());
		}

		Preferences.Default.Set("DarkMode", DarkModeToggle.IsToggled);
		Preferences.Default.Set("CustomBallImage", CustomBallToggle.IsToggled);
		Preferences.Default.Set("PowerUps", PowerUpSwitch.IsToggled);
    }

    private async void BackButton_Pressed(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("main");
    }
}