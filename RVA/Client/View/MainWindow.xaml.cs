using Client.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            DataContext = new MainViewModel();

        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is MainViewModel vm)
                vm.SearchCommand.Execute(null);
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.SearchQuery = string.Empty;
                vm.LoadObservatories();
            }
        }

    }
}
