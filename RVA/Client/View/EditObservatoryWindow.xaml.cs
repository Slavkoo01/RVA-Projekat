using Client.ViewModel.Helper;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.View
{
    public partial class EditObservatoryWindow : Window
    {
        public EditObservatoryWindow()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is EditObservatoryViewModel vm))
            {
                DialogResult = false;
                return;
            }

            vm.ValidateAll();

            if (vm.HasErrors)
            {
                var allErrors = vm.GetErrors(null)?
                    .Cast<string>()
                    .Distinct()
                    .ToArray() ?? new string[0];

                MessageBox.Show($"Please fix validation errors before saving:\n\n{string.Join("\n", allErrors)}",
                                "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);

                FocusFirstInvalidControl(this);

                return;
            }
            
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void FocusFirstInvalidControl(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is FrameworkElement fe)
                {
                    var errors = Validation.GetErrors(fe);
                    if (errors != null && errors.Count > 0)
                    {
                        fe.Focus();
                        return;
                    }
                }

                FocusFirstInvalidControl(child);
            }
        }
    }
}
