using CrossPlatform.Drawables;
using System.Timers;

namespace CrossPlatform
{

	public partial class GamePage : ContentPage
	{
		public GamePage()
		{
			InitializeComponent();

			
			var timer = new System.Timers.Timer(1000);
			timer.Elapsed += new System.Timers.ElapsedEventHandler(nextFrame);
			timer.Start();
		}

		public void nextFrame(object source, ElapsedEventArgs e)
		{
			var graphicsView = this.GameDisplay;
			graphicsView.Invalidate();
		}
	}
}