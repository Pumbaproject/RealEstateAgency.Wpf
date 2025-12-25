using System;
using System.Globalization;
using System.Windows.Data;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Converters;

public class RequestTypeRuConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not RequestType t) return value?.ToString() ?? "";

        return t switch
        {
            RequestType.Rent => "Аренда",
            RequestType.Buy => "Покупка",
            RequestType.Sell => "Продажа",
            _ => t.ToString()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
