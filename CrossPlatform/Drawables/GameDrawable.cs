using System;
using System.Collections.Generic;
using System.Text;
namespace CrossPlatform.Drawables
{
    public class GameDrawable : IDrawable
    {
        public static string[,] levelLayout =
            {
                {"Blank","Blank","Blank","Blank","Blank", "Blank",
                "Blank","Blank","Blank","Blank","Blank", "Blank",
                "Normal","Normal","Double","Double","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Power","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",},

                {"Blank","Blank","Blank","Blank","Blank", "Blank",
                "Blank","Blank","Blank","Blank","Blank", "Blank",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Stone","Stone","Double","Double","Stone","Stone",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Double","Double","Power","Normal","Double","Double",
                "Normal","Normal","Stone","Stone","Normal","Normal",},

                {"Blank","Blank","Blank","Blank","Blank", "Blank",
                "Blank","Blank","Blank","Blank","Blank", "Blank",
                "Double","Double","Double","Double","Double","Double",
                "Normal","Normal","Stone","Stone","Normal","Normal",
                "Double","Stone","Normal","Power","Stone","\"Double\"",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Double","Double","Double","Double","Double","Double",
                "Double","Stone","Double","Double","Stone","Double",}
            };
        public static string gameState = "Start";
        public static float paddlePosition = 125;
        public static int paddleVelocity = 0;
        public static int currentLevel = 0;
        public static int Score = 0;
        public static Microsoft.Maui.Graphics.IImage? ballImage;
        int ballAmount = 1;
        List<int> ballPositionX = new List<int> { 150 };
        List<int> ballPositionY = new List<int> { 540 };
        List<int> ballVelocityX = new List<int> { 1 };
        List<int> ballVelocityY = new List<int> { -5 };
        public static bool powerUpsEnabled = Preferences.Default.Get("PowerUps",true);
        public static bool customBallEnabled = Preferences.Default.Get("CustomBallImage",false);
        RectF[] brickReferences = new RectF[48];
        public void Draw(ICanvas canvas, RectF DrawableRect)
        {
            switch (gameState)
            {
                default: break;
                case "Start": drawStart(canvas, DrawableRect); break;
                case "Game": drawGame(canvas, DrawableRect); break;
            }
        }

        private void drawGame(ICanvas canvas, RectF DrawableRect)
        {
            var brickDrawX = 0;
            var brickDrawY = 0;
            var colorTemp = Colors.White;
            for (var i = 0; i < levelLayout.GetLength(1); i++)
            {

                switch (levelLayout[currentLevel, i])
                {
                    case "Blank":
                        if (brickDrawX == 300) { brickDrawX = 0; brickDrawY += 25; }
                        brickDrawX += 50;
                        break;
                    default:
                        if (brickDrawX == 300) { brickDrawX = 0; brickDrawY += 25; }

                        switch (brickDrawY)
                        {
                            default: canvas.FillColor = Colors.White; break;
                            case 50: canvas.FillColor = Colors.Red; colorTemp = Colors.Red; break;
                            case 75: canvas.FillColor = Colors.Orange; colorTemp = Colors.Orange; break;
                            case 100: canvas.FillColor = Colors.Green; colorTemp = Colors.Green; break;
                            case 125: canvas.FillColor = Colors.Blue; colorTemp = Colors.Blue; break;
                            case 150: canvas.FillColor = Colors.Purple; colorTemp = Colors.Purple; break;
                            case 175: canvas.FillColor = Colors.Cyan; colorTemp = Colors.Cyan; break;
                        }
                        if (levelLayout[currentLevel, i] == "Double")
                        {
                            canvas.FillColor = colorTemp.AddLuminosity(-0.2f);
                        }
                        
                        brickReferences[i] = new RectF(brickDrawX, brickDrawY, 50, 25);
                        canvas.FillRectangle(brickReferences[i]);
                        brickDrawX += 50;
                        break;
                }
            }

            canvas.FillColor = Colors.Grey;
            canvas.FillRectangle(paddlePosition, 600, 50, 15);

            for (int i = 0; i < ballAmount; i++)
            {
                if (ballPositionX[i]-15 <= DrawableRect.Left ||
                    ballPositionX[i]+15 >= DrawableRect.Right )
                {
                    ballVelocityX[i] = ballVelocityX[i] * -1;
                }
                if (ballPositionY[i] - 15 <= DrawableRect.Top)
                {
                    ballVelocityY[i] = ballVelocityY[i] * -1;
                }
                if (ballPositionY[i] +15 >= DrawableRect.Bottom)
                {
                    gameState = "Fail";
                }

                for (var j = 0; j < levelLayout.GetLength(1); j++)
                {
                    if (ballPositionX[i] - 15 == brickReferences[j].Left  &&
                        ballPositionY[i] <= brickReferences[j].Bottom &&
                        ballPositionY[i] >= brickReferences[j].Top)
                    {
                        ballVelocityX[i] = ballVelocityX[i] * -1;
                    }
                    else if (ballPositionX[i] + 15 == brickReferences[j].Right &&
                        ballPositionY[i] <= brickReferences[j].Bottom &&
                        ballPositionY[i] >= brickReferences[j].Top)
                    {
                        ballVelocityX[i] = ballVelocityX[i] * -1;
                    }
                    else if (ballPositionY[i] - 15 == brickReferences[j].Bottom &&
                        ballPositionX[i] <= brickReferences[j].Right &&
                        ballPositionX[i] >= brickReferences[j].Left)
                    {
                        ballVelocityY[i] = ballVelocityY[i] * -1;
                        
                    }
                    else if (ballPositionY[i] + 15 == brickReferences[j].Top &&
                        ballPositionX[i] <= brickReferences[j].Right &&
                        ballPositionX[i] >= brickReferences[j].Left)
                    {
                        ballVelocityY[i] = ballVelocityY[i] * -1;
                    }
                }

                if ((ballPositionY[i] + 15 >= 600 &&
                    ballPositionY[i] +15 <= 605) &&
                    ballPositionX[i] >= paddlePosition &&
                    ballPositionX[i] <= paddlePosition+50)
                {
                    ballVelocityY[i] = -5;
                    ballVelocityX[i] += paddleVelocity;
                }
                


                ballPositionX[i] += ballVelocityX[i];
                ballPositionY[i] += ballVelocityY[i];
                if (customBallEnabled)
                {
                    PathF path = new PathF();
                    path.AppendCircle(ballPositionX[i], ballPositionY[i], 15);
                    canvas.ClipPath(path);
                    canvas.DrawImage(ballImage, ballPositionX[i] - 15, ballPositionY[i] - 15, 30, 30);
                }
                else
                {
                    canvas.FillColor = Colors.Bisque;
                    canvas.FillCircle(ballPositionX[i], ballPositionY[i], 15);
                }
            }
        }

        private void drawStart(ICanvas canvas, RectF DrawableRect)
        {
            canvas.Font = new Microsoft.Maui.Graphics.Font("dpcomic");
            canvas.FontColor = Colors.White;
            canvas.DrawString("Click to begin game", 150, 250, HorizontalAlignment.Center);
        }
    }
}

