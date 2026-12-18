using CrossPlatform.Drawables;
using System.Timers;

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

		public void nextFrame(object source, ElapsedEventArgs e)
		{
			var graphicsView = this.GameDisplay;
			graphicsView.Invalidate();
		}

        private void GameDisplay_StartInteraction(object sender, TouchEventArgs e)
        {
			if (GameDrawable.gameState == "Start") { GameDrawable.gameState = "Game"; }
        }

        private void GameDisplay_DragInteraction(object sender, TouchEventArgs e)
        {
			if (e.Touches.Length > 0)
			{
				PointF currentPosition = e.Touches[0];
				if (currentPosition.X - 25 > 0 && currentPosition.X - 25 < 250)
				{
					GameDrawable.paddleVelocity = (int)(GameDrawable.paddlePosition - currentPosition.X);
					GameDrawable.paddlePosition = currentPosition.X - 25;
				}
			}
        }
    }
}