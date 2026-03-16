using System;
using System.Globalization;
using System.Windows.Data;

namespace Nightfarerpie.App.Converters;

public sealed class BarWidthConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2)
        {
            return 0d;
        }

        if (values[0] is double percent &&
            values[1] is double totalWidth)
        {
            percent = Math.Clamp(percent, 0, 100);
            return totalWidth * (percent / 100d);
        }

        return 0d;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

