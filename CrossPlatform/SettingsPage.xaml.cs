namespace CrossPlatform;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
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
}