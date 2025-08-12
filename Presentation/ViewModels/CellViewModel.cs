// CellViewModel.cs
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;


namespace TetrisGame.Presentation.ViewModels
{
    // Упрощённая версия (без избыточных методов):
    public class CellViewModel : INotifyPropertyChanged
    {
        private Brush _color;
        public Brush Color
        {
            get => _color;
            set
            {
                _color = value;
                OnPropertyChanged(); // Используем CallerMemberName
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
