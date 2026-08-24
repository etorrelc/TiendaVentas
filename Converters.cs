using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TiendaVentas
{
    /// <summary>
    /// Convertidor: Obtiene la primera letra de un string
    /// Para mostrar la inicial del nombre del producto en el círculo
    /// </summary>
    public class FirstLetterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string texto && !string.IsNullOrEmpty(texto))
            {
                return texto.Substring(0, 1).ToUpper();
            }
            return "?";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Convertidor: Convierte null o string vacío a Visibility.Collapsed
    /// Para ocultar la descripción si está vacía
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string texto && !string.IsNullOrEmpty(texto))
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}