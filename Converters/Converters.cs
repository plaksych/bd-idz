using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DatabaseIDZ.Converters
{
    public class StatusBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var booking = value as DatabaseIDZ.Models.Booking;
            if (booking == null) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B7280"));

            string status = booking.StatusBooking?.Trim();
            if (status == "Закончен")
            {
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981")); // Emerald green
            }
            else if (status == "В процессе")
            {
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B")); // Amber
            }
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B7280")); // Gray
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
