using System;
using System.Globalization;
using System.Windows.Data;

namespace MeshSetPlugin;

internal class MeshSetElementItemToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		FrostyMeshSetEditor.MeshSetElementItem meshSetElementItem = (FrostyMeshSetEditor.MeshSetElementItem)value;
		return (meshSetElementItem.Name != "") ? meshSetElementItem.Name : "<<unnamed>>";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
