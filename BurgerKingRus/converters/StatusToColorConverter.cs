using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BurgerKingRus.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "New" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),        // Синий
                    "InProgress" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),  // Оранжевый
                    "Completed" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),   // Зеленый
                    "Cancelled" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),   // Красный
                    _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))            // Серый
                };
            }
            return new SolidColorBrush(Color.FromRgb(158, 158, 158));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}