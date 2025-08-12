//MainWiindow.xaml.cs
using System.Windows;
using System.Windows.Input;
using TetrisGame.Presentation.ViewModels;

namespace TetrisGame.Presentation.Views
{
    public partial class MainWindow : Window

    {
        public MainWindow()
        {
            // Убедитесь, что это именно InitializeComponent (с большой буквы C)
            InitializeComponent();


            // Подписка на события
            this.KeyDown += MainWindow_KeyDown;
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is TetrisViewModel vm && vm.MoveCommand?.CanExecute(e.Key) == true)
            {
                vm.MoveCommand.Execute(e.Key);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            // Явное указание полного пространства имен
            System.Windows.Application.Current.Shutdown();
        }
    }
}
