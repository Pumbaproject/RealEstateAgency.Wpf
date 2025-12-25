using System;
using System.Globalization;
using System.Windows.Data;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Converters;

public class OfferTypeRuConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not OfferType t) return value?.ToString() ?? "";

        return t switch
        {
            OfferType.Rent => "Аренда",
            OfferType.Sale => "Продажа",
            _ => t.ToString()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
