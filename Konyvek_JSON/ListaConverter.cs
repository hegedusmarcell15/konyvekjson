using System.Globalization;
using System.Windows.Data;

namespace Konyvek_JSON
{
    // A listákat (szerzők, kategóriák) vesszővel elválasztott szövegként jeleníti meg.
    public class ListaConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is IEnumerable<string> lista ? string.Join(", ", lista) : "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
