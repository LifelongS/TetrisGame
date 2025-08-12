//App.xaml.cs
using System;
using System.Windows;
using TetrisGame.Presentation.Views;

namespace TetrisGame
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Явное создание окна через полный путь
                var mainWindow = new Presentation.Views.MainWindow();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}

