using CrossPlatform.Drawables;
using System.Timers;
#if WINDOWS
using Microsoft.Maui.Graphics.Win2D;
#else
using Microsoft.Maui.Graphics.Platform;
#endif
namespace CrossPlatform
{

	public partial class GamePage : ContentPage
	{
		public GamePage()
		{
			InitializeComponent();

			var timer = new System.Timers.Timer(20);
			timer.Elapsed += new System.Timers.ElapsedEventHandler(nextFrame);
			timer.Start();
		}
		protected async override void OnAppearing()
		{
			base.OnAppearing();
			bool darkMode = Preferences.Default.Get("DarkMode", false);
			if (darkMode)
			{
				Resources.MergedDictionaries.Add(new DarkTheme());
			}

			GameDrawable.gameState = "Start";
			GameDrawable.currentLevel = 0;


            string filePath = Path.Combine(FileSystem.AppDataDirectory, "ballImage.png");
			if (!File.Exists(filePath))
			{
                using Stream sourceStream = await FileSystem.Current.OpenAppPackageFileAsync("ball_image.png");
				await sourceStream.CopyToAsync(File.Create(filePath));
            }
			using FileStream stream = File.OpenRead(filePath);
#if WINDOWS
			var loadingService = new W2DImageLoadingService();
			GameDrawable.ballImage = loadingService.FromStream(stream);
#else
			GameDrawable.ballImage = PlatformImage.FromStream(stream);
#endif
		}

        public void nextFrame(object source, ElapsedEventArgs e)
		{
			var graphicsView = this.GameDisplay;
			graphicsView.Invalidate();
			
		}

        private void GameDisplay_StartInteraction(object sender, TouchEventArgs e)
        {
			if (GameDrawable.gameState == "Start") { GameDrawable.gameState = "Game"; }
			if (GameDrawable.gameState == "NextStage") 
			{
				GameDrawable.gameState = "Game";
                GameDrawable.currentLevel++;
                ResetGame();
            }
			if (GameDrawable.gameState == "Win" || GameDrawable.gameState == "Fail")
			{
				GameDrawable.gameState = "Start";
				GameDrawable.currentLevel = 0;
				ResetGame();
				GameDrawable.Score = 0;
			}
        }

        private void GameDisplay_DragInteraction(object sender, TouchEventArgs e)
        {
			if (e.Touches.Length > 0)
			{
				PointF currentPosition = e.Touches[0];
				if (currentPosition.X - 25 > 0 && currentPosition.X - 25 < 250)
				{
					GameDrawable.paddleVelocity = ((int)(GameDrawable.paddlePosition - currentPosition.X) /10);
					GameDrawable.paddlePosition = currentPosition.X - 25;
					
				}
			}
        }

        private async void BackButton_Pressed(object sender, EventArgs e)
        {
			await Shell.Current.GoToAsync("main");
        }

		private void ResetGame()
		{
            
            GameDrawable.ballPositionX = new List<int> { 150, 150, 150 };
            GameDrawable.ballPositionY = new List<int> { 540, 540, 540 };
            GameDrawable.ballVelocityX = new List<int> { -1, 1, -1 };
            GameDrawable.ballVelocityY = new List<int> { -5, -5, -2 };
            GameDrawable.ballAmount = 1;
            Array.Copy(GameDrawable.levelLayoutBackUp, GameDrawable.levelLayout, GameDrawable.levelLayout.Length);
        }
    }
}