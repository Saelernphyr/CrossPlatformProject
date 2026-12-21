using System;
using System.Collections.Generic;
using System.Text;
namespace CrossPlatform.Drawables
{
    public class GameDrawable : IDrawable
    {
        
        public static string[,] levelLayout = {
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
                "Double","Stone","Normal","Power","Stone","Double",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Double","Double","Double","Double","Double","Double",
                "Double","Stone","Double","Double","Stone","Double",}
            };

        public static string[,] levelLayoutBackUp = {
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
                "Double","Stone","Normal","Power","Stone","Double",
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
        float powerUpPositionX = 800;
        float powerUpPositionY = 150;
        public static int ballAmount = 1;
        public static List<int> ballPositionX = new List<int> { 150, 150, 150 };
        public static List<int> ballPositionY = new List<int> { 540, 540, 540 };
        public static List<int> ballVelocityX = new List<int> { -1, 1, -1 };
        public static List<int> ballVelocityY = new List<int> { -5, -5, -2 };
        public static bool powerUpsEnabled = Preferences.Default.Get("PowerUps", true);
        public static bool customBallEnabled = Preferences.Default.Get("CustomBallImage", false);
        RectF[] brickReferences = new RectF[48];
        public void Draw(ICanvas canvas, RectF DrawableRect)
        {
            switch (gameState)
            {
                default: break;
                case "Start": drawStart(canvas, DrawableRect); break;
                case "Game": drawGame(canvas, DrawableRect); break;
                case "NextStage": drawContinue(canvas, DrawableRect); break;
                case "Win": drawWin(canvas, DrawableRect); break;
                case "Fail": drawFail(canvas, DrawableRect); break;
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
                        brickReferences[i] = new RectF(0, 0, 0, 0);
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
                        if ((levelLayout[currentLevel, i]) == "Stone"){
                            canvas.FillColor = Colors.DarkGray;
                        }

                        brickReferences[i] = new RectF(brickDrawX, brickDrawY, 50, 25);
                        canvas.FillRectangle(brickReferences[i]);
                        brickDrawX += 50;
                        break;
                }
            }

            canvas.FillColor = Colors.Grey;
            canvas.FillRectangle(paddlePosition, 600, 50, 10);
            if (powerUpsEnabled)
            {
                powerUpPositionY += 2;
                canvas.FillColor = Colors.Cyan;
                canvas.FillCircle(powerUpPositionX, powerUpPositionY, 10);
                if (powerUpPositionY == 600 && powerUpPositionX > paddlePosition && powerUpPositionX < paddlePosition + 50)
                {
                    powerUpPositionY = 800;
                    ballAmount = 3;
                }
            }

            for (int i = ballAmount-1; i >= 0; i--)
            {
                if (ballPositionX[i] - 10 <= DrawableRect.Left ||
                    ballPositionX[i] + 10 >= DrawableRect.Right)
                {
                    ballVelocityX[i] = ballVelocityX[i] * -1;
                }
                if (ballPositionY[i] - 10 <= DrawableRect.Top)
                {
                    ballVelocityY[i] = ballVelocityY[i] * -1;
                }
                if (ballPositionY[i] + 10 >= DrawableRect.Bottom)
                {
                    if (ballAmount == 1)
                    {
                        gameState = "Fail";
                    }
                    else
                    {
                        ballAmount--;
                        ballPositionX.RemoveAt(i);
                        ballPositionY.RemoveAt(i);
                        ballVelocityX.RemoveAt(i);
                        ballVelocityY.RemoveAt(i);
                        return;
                    }
                }


                for (var j = 0; j < levelLayout.GetLength(1); j++)
                {
                    if (ballPositionX[i] - 10 == brickReferences[j].Left &&
                        ballPositionY[i] <= brickReferences[j].Bottom &&
                        ballPositionY[i] >= brickReferences[j].Top)
                    {
                        ballVelocityX[i] = ballVelocityX[i] * -1;
                        brickBreak(brickReferences[j], j);
                    }
                    else if (ballPositionX[i] + 10 == brickReferences[j].Right &&
                        ballPositionY[i] <= brickReferences[j].Bottom &&
                        ballPositionY[i] >= brickReferences[j].Top)
                    {
                        ballVelocityX[i] = ballVelocityX[i] * -1;
                        brickBreak(brickReferences[j], j);
                    }
                    else if (ballPositionY[i] - 10 == brickReferences[j].Bottom &&
                        ballPositionX[i] <= brickReferences[j].Right &&
                        ballPositionX[i] >= brickReferences[j].Left)
                    {
                        ballVelocityY[i] = ballVelocityY[i] * -1;
                        brickBreak(brickReferences[j], j);

                    }
                    else if (ballPositionY[i] + 10 == brickReferences[j].Top &&
                        ballPositionX[i] <= brickReferences[j].Right &&
                        ballPositionX[i] >= brickReferences[j].Left)
                    {
                        ballVelocityY[i] = ballVelocityY[i] * -1;
                        brickBreak(brickReferences[j], j);
                    }
                }

                if ((ballPositionY[i] + 10 >= 600 &&
                    ballPositionY[i] + 10 <= 605) &&
                    ballPositionX[i] >= paddlePosition &&
                    ballPositionX[i] <= paddlePosition + 50)
                {
                    ballVelocityY[i] = -5;
                    if (paddleVelocity > 2)
                    {
                        paddleVelocity = 2;
                    }
                    else if (paddleVelocity < -2)
                    {
                        paddleVelocity = -2;
                    }
                    ballVelocityX[i] += paddleVelocity;
                }



                ballPositionX[i] += ballVelocityX[i];
                ballPositionY[i] += ballVelocityY[i];
                if (customBallEnabled)
                {
                    canvas.SaveState();
                    PathF path = new PathF();
                    path.AppendCircle(ballPositionX[i], ballPositionY[i], 10);
                    canvas.ClipPath(path);
                    canvas.DrawImage(ballImage, ballPositionX[i] - 10, ballPositionY[i] - 10, 20, 20);
                    canvas.RestoreState();
                }
                else
                {
                    canvas.FillColor = Colors.Bisque;
                    canvas.FillCircle(ballPositionX[i], ballPositionY[i], 10);
                }

                
            }

            
        }

        private void drawStart(ICanvas canvas, RectF DrawableRect)
        {
            canvas.Font = new Microsoft.Maui.Graphics.Font("dpcomic");
            canvas.FontColor = Colors.White;
            canvas.DrawString("Click to begin game", 150, 250, HorizontalAlignment.Center);
            
        }

        private void brickBreak(RectF brick, int index)
        {
            switch(levelLayout[currentLevel, index])
            {
                default: break;
                case "Power":
                    powerUpPositionX = brick.X + 25;
                    powerUpPositionY = brick.Y - 12;
                    levelLayout[currentLevel, index] = "Blank";
                    Score += 100;
                    WinCheck();
                    break;
                case "Normal":
                    levelLayout[currentLevel, index] = "Blank";
                    Score += 100;
                    WinCheck();
                    break;
                case "Double":
                    levelLayout[currentLevel, index] = "Normal";
                    Score += 100;
                    break;
                

            }
        }
        private void WinCheck()
        {
            bool isWon = true;
            for (var i = 0; i < levelLayout.GetLength(1); i++)
            {
                if (levelLayout[currentLevel, i] != "Blank" && levelLayout[currentLevel, i] != "Stone")
                {
                    isWon = false;
                }
            }
            if (isWon)
            {
                if (currentLevel != 2)
                {
                    gameState = "NextStage";
                }
                else
                {
                    gameState = "Win";
                }
            }
        }

        private void drawContinue(ICanvas canvas, RectF DrawableRect)
        {
            canvas.Font = new Microsoft.Maui.Graphics.Font("dpcomic");
            canvas.FontColor = Colors.White;
            canvas.DrawString("Score:", 150, 250, HorizontalAlignment.Center);
            canvas.DrawString(Score.ToString(), 150, 275, HorizontalAlignment.Center);
            canvas.DrawString("Tap to continue to next stage", 150, 325, HorizontalAlignment.Center);
        }

        private void drawWin(ICanvas canvas, RectF DrawableRect)
        {
            canvas.Font = new Microsoft.Maui.Graphics.Font("dpcomic");
            canvas.FontColor = Colors.White;
            canvas.DrawString("Final Score:", 150, 250, HorizontalAlignment.Center);
            canvas.DrawString(Score.ToString(), 150, 275, HorizontalAlignment.Center);
            canvas.DrawString("Congratulations! Tap to restart from level 1", 150, 325, HorizontalAlignment.Center);
        }

        private void drawFail(ICanvas canvas, RectF DrawableRect)
        {
            canvas.Font = new Microsoft.Maui.Graphics.Font("dpcomic");
            canvas.FontColor = Colors.White;
            canvas.DrawString("Final Score:", 150, 250, HorizontalAlignment.Center);
            canvas.DrawString(Score.ToString(), 150, 275, HorizontalAlignment.Center);
            canvas.DrawString("You lost! Tap to restart from level 1", 150, 325, HorizontalAlignment.Center);
        }
    }
}

