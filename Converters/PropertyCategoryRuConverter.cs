using System;
using System.Globalization;
using System.Windows.Data;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Converters;

public class PropertyCategoryRuConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not PropertyCategory c) return value?.ToString() ?? "";

        return c switch
        {
            PropertyCategory.Apartment => "Квартира",
            PropertyCategory.House => "Дом",
            PropertyCategory.Room => "Комната",
            PropertyCategory.Commercial => "Коммерческая недвижимость",
            PropertyCategory.Land => "Земельный участок",
            PropertyCategory.Other => "Другое",
            _ => c.ToString()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
