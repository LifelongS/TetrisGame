using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;
using TetrisGame.Application.Services;
using TetrisGame.Presentation.Commands;
using TetrisGame.Domain.Models;


namespace TetrisGame.Presentation.ViewModels
{    public class TetrisViewModel : INotifyPropertyChanged
    {
        private readonly GameEngine _engine;
        private int _score;
        private bool _isGameOver;
        private Tetromino _nextPiece;
        private ObservableCollection<CellViewModel> _nextPieceCells = new ObservableCollection<CellViewModel>();
        private ObservableCollection<CellViewModel> _boardCells;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<CellViewModel> NextPieceCells
        {
            get => _nextPieceCells;
            set { _nextPieceCells = value; OnPropertyChanged(); }
        }

        public int Score
        {
            get => _score;
            set { _score = value; OnPropertyChanged(); }
        }

        public bool IsGameOver
        {
            get => _isGameOver;
            set { _isGameOver = value; OnPropertyChanged(); }
        }

        public Tetromino NextPiece
        {
            get => _nextPiece;
            set { _nextPiece = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CellViewModel> BoardCells
        {
            get => _boardCells;
            set
            {
                _boardCells = value;
                OnPropertyChanged();
            }
        }

        public ICommand MoveCommand { get; }
        public ICommand StartNewGameCommand { get; }

        public TetrisViewModel()
        {
            // Инициализация коллекции ячеек
            _boardCells = new ObservableCollection<CellViewModel>();
            InitializeEmptyBoard();

            _engine = new GameEngine(20, 10);

            // Подписка на события движка
            _engine.ScoreUpdated += OnScoreUpdated;
            _engine.NextPieceUpdated += OnNextPieceUpdated;
            _engine.BoardUpdated += OnBoardUpdated;
            _engine.GameOver += OnGameOver;

            MoveCommand = new RelayCommand(
                execute: key => _engine.HandleInput((Key)key),
                canExecute: _ => !IsGameOver
            );

            StartNewGameCommand = new RelayCommand(_ => StartNewGame());

            StartNewGame();
        }

        private void InitializeEmptyBoard()
        {
            BoardCells.Clear();
            for (int i = 0; i < 20 * 10; i++)
            {
                BoardCells.Add(new CellViewModel { Color = Brushes.Transparent });
            }
        }

        private void OnScoreUpdated(int newScore)
        {
            Score = newScore;
        }

        private void OnNextPieceUpdated(Tetromino piece)
        {
            NextPiece = piece;
            UpdateNextPiecePreview(); //21 апреля
        }

        private void OnBoardUpdated(bool[,] state)
        {
            // Проверка корректности размера состояния
            if (state == null || state.GetLength(0) != 20 || state.GetLength(1) != 10)
            {
                return;
            }

            // Обновляем цвет всех ячеек на основе статичных блоков и текущей фигуры
            for (int row = 0; row < 20; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    int index = row * 10 + col;
                    // Устанавливаем базовый цвет (статичные блоки и текущая фигура)
                    BoardCells[index].Color = state[row, col]
                        ? Brushes.Gray
                        : Brushes.Transparent;
                }
            }

            // Если текущая фигура активна, обновляем её цвет
            if (_engine.CurrentPiece != null)
            {
                Tetromino current = _engine.CurrentPiece;
                for (int r = 0; r < current.Shape.GetLength(0); r++)
                {
                    for (int c = 0; c < current.Shape.GetLength(1); c++)
                    {
                        if (current.Shape[r, c] == 1)
                        {
                            int actualRow = current.Row + r;
                            int actualCol = current.Column + c;

                            // Проверяем границы
                            if (actualRow >= 0 && actualRow < 20 &&
                                actualCol >= 0 && actualCol < 10)
                            {
                                int index = actualRow * 10 + actualCol;
                                BoardCells[index].Color = current.Color; // Цвет фигуры
                            }
                        }
                    }
                }
            }
        }

        private void OnGameOver()
        {
            IsGameOver = true;
        }

        public void StartNewGame()
        {
            // Сброс коллекции ячеек
            InitializeEmptyBoard();
            _engine.StartGame();
            IsGameOver = false;
            Score = 0;
        }

        protected virtual void OnPropertyChanged(
            [System.Runtime.CompilerServices.CallerMemberName]
            string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UpdateNextPiecePreview()
        {
            NextPieceCells.Clear();
            if (NextPiece == null) return;

            // Размер предпросмотра 4x4
            for (int i = 0; i < 4 * 4; i++)
            {
                NextPieceCells.Add(new CellViewModel { Color = Brushes.Transparent });
            }

            // Центрирование фигуры в 4x4 сетке
            int offsetRow = (4 - NextPiece.Shape.GetLength(0)) / 2;
            int offsetCol = (4 - NextPiece.Shape.GetLength(1)) / 2;

            for (int r = 0; r < NextPiece.Shape.GetLength(0); r++)
            {
                for (int c = 0; c < NextPiece.Shape.GetLength(1); c++)
                {
                    if (NextPiece.Shape[r, c] == 1)
                    {
                        int index = (r + offsetRow) * 4 + (c + offsetCol);
                        NextPieceCells[index].Color = NextPiece.Color;
                    }
                }
            }
        }
    }
}