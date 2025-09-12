using Client.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Client.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();

            _vm = new MainViewModel();
            DataContext = _vm;

            Loaded += MainWindow_Loaded;

            if (_vm.UndoCommand != null)
                InputBindings.Add(new KeyBinding(_vm.UndoCommand, Key.Z, ModifierKeys.Control));
            if (_vm.RedoCommand != null)
                InputBindings.Add(new KeyBinding(_vm.RedoCommand, Key.Y, ModifierKeys.Control));

            if (_vm.SearchCommand != null)
                InputBindings.Add(new KeyBinding(_vm.SearchCommand, Key.F, ModifierKeys.Control));
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var tb = this.FindName("TbSearch") as System.Windows.Controls.TextBox;
            tb?.Focus();
            tb?.SelectAll();
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is MainViewModel vm)
                vm.SearchCommand?.Execute(null);
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.SearchQuery = string.Empty;
                vm.SearchCommand?.Execute(null);
            }
        }
    }
}
