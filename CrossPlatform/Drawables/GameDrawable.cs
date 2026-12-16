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
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",
                "Normal","Normal","Normal","Normal","Normal","Normal",}
            } ;

        public void Draw(ICanvas canvas, RectF DrawableRect)
        {
            var brickDrawX = 0;
            var brickDrawY = 0;
            for (var i = 0; i < levelLayout.GetLength(1); i++)
            {
                
                switch (levelLayout[0, i])
                {
                    case "Blank":
                        if (brickDrawX == 300) { brickDrawX = 0; brickDrawY += 25; } 
                        brickDrawX += 50; 
                        break;
                    default : 
                        if (brickDrawX == 300) { brickDrawX = 0; brickDrawY += 25; }
                        
                        switch (brickDrawY)
                        {
                            default: canvas.FillColor = Colors.White; break;
                            case 50: canvas.FillColor = Colors.Red; break;
                            case 75: canvas.FillColor = Colors.Orange; break;
                            case 100: canvas.FillColor = Colors.Green; break;
                            case 125: canvas.FillColor = Colors.Blue; break;
                            case 150: canvas.FillColor = Colors.Purple; break;
                            case 175: canvas.FillColor = Colors.Cyan; break;
                        }

                        canvas.FillRectangle(brickDrawX, brickDrawY, 50, 25);
                        brickDrawX += 50;
                        break;
                }
            }
        }
    }
}

