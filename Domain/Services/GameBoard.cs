//GameBoard.cs

using System;
using TetrisGame.Domain.Models; // Добавляем using для доступа к Tetromino

namespace TetrisGame.Domain.Services
{
    //GameBoard.cs - хранение состояния поля, статические блоки

    public class GameBoard
    {
        public int[,] Grid { get; private set; }
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public GameBoard(int rows, int cols)
        {
            Rows = rows;
            Columns = cols;
            Grid = new int[rows, cols];
        }

        public void MergePiece(Tetromino piece)
        {
            if (piece == null)
                throw new ArgumentNullException(nameof(piece));

            for (int r = 0; r < piece.Shape.GetLength(0); r++)
            {
                for (int c = 0; c < piece.Shape.GetLength(1); c++)
                {
                    if (piece.Shape[r, c] == 1)
                    {
                        int row = piece.Row + r;
                        int col = piece.Column + c;

                        // Проверка выхода за границы
                        if (row >= 0 && row < Rows && col >= 0 && col < Columns)
                        {
                            Grid[row, col] = 1; // Заполняем клетку
                        }
                    }
                }
            }
        }

        public int ClearLines()
        {
            int linesCleared = 0;

            for (int r = Rows - 1; r >= 0; r--)
            {
                bool lineFull = true;

                // Проверяем, заполнена ли строка
                for (int c = 0; c < Columns; c++)
                {
                    if (Grid[r, c] == 0)
                    {
                        lineFull = false;
                        break;
                    }
                }

                if (lineFull)
                {
                    linesCleared++;

                    // Сдвигаем все строки выше вниз
                    for (int i = r; i > 0; i--)
                    {
                        for (int j = 0; j < Columns; j++)
                        {
                            Grid[i, j] = Grid[i - 1, j];
                        }
                    }

                    // Очищаем верхнюю строку
                    for (int j = 0; j < Columns; j++)
                    {
                        Grid[0, j] = 0;
                    }

                    // Повторно проверяем текущую строку (так как она теперь содержит новую строку сверху)
                    r++;
                }
            }

            return linesCleared;
        }

        // Дополнительный метод для проверки позиции
        public bool IsValidPosition(Tetromino piece, int deltaRow = 0, int deltaCol = 0)
        {
            for (int r = 0; r < piece.Shape.GetLength(0); r++)
            {
                for (int c = 0; c < piece.Shape.GetLength(1); c++)
                {
                    if (piece.Shape[r, c] == 1)
                    {
                        int newRow = piece.Row + r + deltaRow;
                        int newCol = piece.Column + c + deltaCol;

                        if (newRow < 0 || newRow >= Rows || newCol < 0 || newCol >= Columns)
                            return false;

                        if (Grid[newRow, newCol] != 0)
                            return false;
                    }
                }
            }
            return true;
        }


        // Внутри класса GameBoard (GameBoard.cs)

        public void Clear()
        {
            // Очищаем массив Grid, заполняя его нулями
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    Grid[r, c] = 0;
                }
            }
            // Или можно использовать Array.Clear, если тип int по умолчанию 0
            // Array.Clear(Grid, 0, Grid.Length);
        }
    }
}
