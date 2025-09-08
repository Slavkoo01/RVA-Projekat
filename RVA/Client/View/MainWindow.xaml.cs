using Client.Services;
using Client.ViewModels;
using System.Text;
using System.Windows;

namespace Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            DataContext = new MainViewModel();

        }
    }
}
