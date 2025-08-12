//GameEngine.cs
using System;
using System.Windows.Input;
using System.Windows.Threading;
using TetrisGame.Domain.Models;
using TetrisGame.Domain.Services;


namespace TetrisGame.Application.Services
{
    //GameEngine.cs - игровой цикл, обработка ввода, таймеры

    public class GameEngine
    {
        private readonly GameBoard _board;
        private Tetromino _currentPiece;
        private Tetromino _nextPiece;
        private readonly DispatcherTimer _timer;
        private int _score;
        private bool _isGameOver;
        public Tetromino CurrentPiece => _currentPiece;

        public event Action GameOver;
        public event Action<int> ScoreUpdated;
        public event Action<Tetromino> NextPieceUpdated;
        public event Action<bool[,]> BoardUpdated;

        public GameEngine(int rows, int cols)
        {
            _board = new GameBoard(rows, cols);
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _timer.Tick += (s, e) => GameTick();
        }

        public void StartGame()
        {
            _score = 0;
            _isGameOver = false;
            _board.Clear(); // Нужно добавить метод Clear в GameBoard
            _nextPiece = Tetromino.GetRandom(_board.Columns);
            SpawnPiece();
            _timer.Start();
            ScoreUpdated?.Invoke(_score);
        }

        public void HandleInput(Key key)
        {
            if (_isGameOver || _currentPiece == null)
                return;

            switch (key)
            {
                case Key.Left:
                    if (_board.IsValidPosition(_currentPiece, deltaCol: -1))
                        _currentPiece.Column--;
                    break;

                case Key.Right:
                    if (_board.IsValidPosition(_currentPiece, deltaCol: 1))
                        _currentPiece.Column++;
                    break;

                case Key.Down:
                    if (_board.IsValidPosition(_currentPiece, deltaRow: 1))
                        _currentPiece.Row++;
                    break;

                case Key.Up:
                    RotatePiece();
                    break;
            }

            BoardUpdated?.Invoke(GetBoardState());
        }

        private void GameTick()
        {
            if (_isGameOver) return;

            if (_board.IsValidPosition(_currentPiece, deltaRow: 1))
            {
                _currentPiece.Row++;
            }
            else
            {
                _board.MergePiece(_currentPiece);
                int linesCleared = _board.ClearLines();

                if (linesCleared > 0)
                {
                    _score += linesCleared * 100;
                    ScoreUpdated?.Invoke(_score);
                }

                SpawnPiece();

                if (!_board.IsValidPosition(_currentPiece))
                {
                    _isGameOver = true;
                    _timer.Stop();
                    GameOver?.Invoke();
                }
            }

            BoardUpdated?.Invoke(GetBoardState());
        }

        private void SpawnPiece()
        {
            _currentPiece = _nextPiece ?? Tetromino.GetRandom(_board.Columns);
            _currentPiece.Column = (_board.Columns - _currentPiece.Shape.GetLength(1)) / 2;
            _currentPiece.Row = 0;

            _nextPiece = Tetromino.GetRandom(_board.Columns);
            NextPieceUpdated?.Invoke(_nextPiece); // Это вызывает обновление в VM
        }

        private void RotatePiece()
        {
            // Проверка возможности поворота
            var oldShape = _currentPiece.Shape;
            _currentPiece.Rotate();

            if (!_board.IsValidPosition(_currentPiece))
            {
                _currentPiece.Shape = oldShape;
            }
        }

        private bool[,] GetBoardState()
        {
            var state = new bool[_board.Rows, _board.Columns];

            // Копируем статичные блоки
            for (int r = 0; r < _board.Rows; r++)
                for (int c = 0; c < _board.Columns; c++)
                    state[r, c] = _board.Grid[r, c] == 1;

            // Добавляем текущую фигуру
            if (_currentPiece != null)
            {


                for (int r = 0; r < _currentPiece.Shape.GetLength(0); r++)
                    for (int c = 0; c < _currentPiece.Shape.GetLength(1); c++)
                        if (_currentPiece.Shape[r, c] == 1)
                        {
                            int row = _currentPiece.Row + r;
                            int col = _currentPiece.Column + c;
                            if (row >= 0 && row < _board.Rows && col >= 0 && col < _board.Columns)
                                state[row, col] = true;
                        }

                Console.WriteLine($"Current piece: {_currentPiece?.Color}"); // Проверка наличия фигуры
                return state;
            }

            return state;
        }
    }
}

