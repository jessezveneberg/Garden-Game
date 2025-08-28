using System;
using System.Globalization;
using System.Windows.Data;

namespace GardenGame
{
    public class ErrorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string errorMessage && parameter is string propertyName)
            {
                // Here you would implement your specific error conversion logic
                // For now, just return the error message if it exists
                return errorMessage;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}