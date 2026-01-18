using System.Globalization;

namespace Person.Maui.App.Converters;

public class BoolToTitleConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isNew)
            return isNew ? "Add Person" : "Edit Person";
        return "Person";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
