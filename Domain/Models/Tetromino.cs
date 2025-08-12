//Tetromino.cs
using System;
using System.Windows.Media;

namespace TetrisGame.Domain.Models  // Или просто TetrisGame.Domain
{
    public class Tetromino
    {
        //Tetromino.cs - данные о текущей фигуре (форма, позиция, цвет)
        public int[,] Shape { get; set; }
        public Brush Color { get; set; }
        public int Column { get; set; }
        public int Row { get; set; }

        public Tetromino(int[,] shape, Brush color, int column, int row)
        {
            Shape = shape;
            Color = color;
            Column = column;
            Row = row;
        }

        public static Tetromino GetRandom(int fieldColumns)
        {
            Random rand = new Random();
            int index = rand.Next(0, 7);

            // Примеры 7 фигур Тетриса
            int[][,] shapes = new int[][,]
            {
                new int[,] { { 1, 1, 1, 1 } },                 // I
                new int[,] { { 1, 1 }, { 1, 1 } },             // O
                new int[,] { { 0, 1, 0 }, { 1, 1, 1 } },       // T
                new int[,] { { 0, 1, 1 }, { 1, 1, 0 } },       // S
                new int[,] { { 1, 1, 0 }, { 0, 1, 1 } },       // Z
                new int[,] { { 1, 0, 0 }, { 1, 1, 1 } },       // J
                new int[,] { { 0, 0, 1 }, { 1, 1, 1 } }        // L
            };

            Brush[] colors = new Brush[]
            {
                Brushes.Cyan,
                Brushes.Yellow,
                Brushes.Purple,
                Brushes.Green,
                Brushes.Red,
                Brushes.Blue,
                Brushes.Orange
            };

            var shape = shapes[index];
            var color = colors[index];
            int column = (fieldColumns - shape.GetLength(1)) / 2;
            return new Tetromino(shape, color, column, 0);
        }

        public void Rotate()
        {
            int rows = Shape.GetLength(0);
            int cols = Shape.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    rotated[c, rows - 1 - r] = Shape[r, c];

            Shape = rotated;
        }
    }
}


