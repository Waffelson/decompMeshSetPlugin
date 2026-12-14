using System;
using System.Globalization;
using System.Windows.Data;

namespace MeshSetPlugin;

internal class VariationToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((uint)value).ToString("X8");
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		uint result;
		return uint.TryParse((string)value, NumberStyles.HexNumber, null, out result) ? result : 0u;
	}
}
