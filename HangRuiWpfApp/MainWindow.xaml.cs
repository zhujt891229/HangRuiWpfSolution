using HangRuiWpfApp.ViewModels;
using System.Windows;

namespace HangRuiWpfApp
{
    public partial class MainWindow : Window
    {
        private bool _initialNavigationExecuted;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (_initialNavigationExecuted)
            {
                return;
            }

            _initialNavigationExecuted = true;

            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.NavigateHomeCommand.Execute();
            }
        }
    }
}
