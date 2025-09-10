using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Client.ViewModel.Helper
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public BoolToVisibilityConverter() { }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var invert = parameter?.ToString()?.Equals("Invert", StringComparison.OrdinalIgnoreCase) == true;
            var flag = (value is bool b) && b;
            if (invert) flag = !flag;
            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility v)
            {
                var visible = v == Visibility.Visible;
                var invert = parameter?.ToString()?.Equals("Invert", StringComparison.OrdinalIgnoreCase) == true;
                return invert ? !visible : visible;
            }
            return false;
        }
    }
}
