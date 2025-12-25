using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Windows;

public partial class OfferEditWindow : Window
{
    public PropertyOffer? Result { get; private set; }

    private readonly PropertyOffer? _edit;

    private sealed class ComboItem<T>
    {
        public string Text { get; }
        public T Value { get; }
        public ComboItem(string text, T value) { Text = text; Value = value; }
        public override string ToString() => Text;
    }

    private static List<ComboItem<OfferType>> OfferTypeItems() => new()
    {
        new ComboItem<OfferType>("Аренда", OfferType.Rent),
        new ComboItem<OfferType>("Продажа", OfferType.Sale),
    };

    private static string CategoryRu(PropertyCategory c) => c switch
    {
        PropertyCategory.Apartment => "Квартира",
        PropertyCategory.House => "Дом",
        PropertyCategory.Room => "Комната",
        PropertyCategory.Commercial => "Коммерческая недвижимость",
        PropertyCategory.Land => "Земельный участок",
        PropertyCategory.Other => "Другое",
        _ => c.ToString()
    };

    private static List<ComboItem<PropertyCategory>> CategoryItems()
    {
        var list = new List<ComboItem<PropertyCategory>>();
        foreach (PropertyCategory c in Enum.GetValues(typeof(PropertyCategory)))
            list.Add(new ComboItem<PropertyCategory>(CategoryRu(c), c));
        return list;
    }

    private static bool IsNonResidential(PropertyCategory c)
        => c == PropertyCategory.Land || c == PropertyCategory.Commercial;

    public OfferEditWindow(PropertyOffer? edit)
    {
        InitializeComponent();

        _edit = edit;
        Title = edit is null ? "Добавить предложение" : "Редактировать предложение";

        var typeItems = OfferTypeItems();
        CbType.ItemsSource = typeItems;
        CbType.DisplayMemberPath = nameof(ComboItem<OfferType>.Text);
        CbType.SelectedIndex = 0;

        var catItems = CategoryItems();
        CbCategory.ItemsSource = catItems;
        CbCategory.DisplayMemberPath = nameof(ComboItem<PropertyCategory>.Text);
        CbCategory.SelectedIndex = 0;

        // дефолты (как было)
        TxtRooms.Text = "1";
        TxtFloor.Text = "1";
        TxtTotal.Text = "30";
        TxtLiving.Text = "18";
        TxtKitchen.Text = "8";
        TxtPrice.Text = "50000";

        if (edit is not null)
        {
            var idxType = typeItems.FindIndex(x => Equals(x.Value, edit.Type));
            CbType.SelectedIndex = Math.Max(0, idxType);

            var idxCat = catItems.FindIndex(x => Equals(x.Value, edit.Category));
            CbCategory.SelectedIndex = Math.Max(0, idxCat);

            TxtDistrict.Text = edit.District;
            TxtAddress.Text = edit.Address;
            TxtRooms.Text = edit.Rooms.ToString(CultureInfo.CurrentCulture);

            TxtFloor.Text = edit.Floor?.ToString(CultureInfo.CurrentCulture) ?? "";

            TxtTotal.Text = edit.TotalArea.ToString(CultureInfo.CurrentCulture);
            TxtLiving.Text = edit.LivingArea.ToString(CultureInfo.CurrentCulture);
            TxtKitchen.Text = edit.KitchenArea.ToString(CultureInfo.CurrentCulture);

            ChkLoggia.IsChecked = edit.HasLoggia;
            ChkBalcony.IsChecked = edit.HasBalcony;

            TxtPrice.Text = edit.Price.ToString(CultureInfo.CurrentCulture);
            TxtDescription.Text = edit.HouseDescription;
            TxtConditions.Text = edit.Conditions;
        }

        ApplyCategoryRules();
        TxtDistrict.Focus();
    }

    private static bool IsDistrictCharAllowed(char ch)
        => char.IsLetter(ch) || ch == ' ' || ch == '-' || ch == '.';

    private void TxtDistrict_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !IsDistrictCharAllowed(ch));

    private void DigitsOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !char.IsDigit(ch));

    private void Decimal_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        foreach (var ch in e.Text)
        {
            if (char.IsDigit(ch)) continue;
            if (ch is '.' or ',') continue;
            e.Handled = true;
            return;
        }
    }

    private static bool TryParseDouble(string s, out double value)
        => double.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out value);

    private static bool TryParseDecimal(string s, out decimal value)
        => decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out value);

    private static int TryParseInt(string s, int def)
        => int.TryParse(s, NumberStyles.Integer, CultureInfo.CurrentCulture, out var v) ? v : def;

    private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyCategoryRules();

    private void ApplyCategoryRules()
    {
        if (CbCategory.SelectedItem is not ComboItem<PropertyCategory> item) return;
        var cat = item.Value;

        // Для земельного участка этаж не используется
        if (cat == PropertyCategory.Land)
        {
            TxtFloor.Text = "";
            TxtFloor.IsEnabled = false;
        }
        else
        {
            TxtFloor.IsEnabled = true;
        }

        // Опции неактуальны для земли/коммерции
        var noOptions = (cat == PropertyCategory.Land || cat == PropertyCategory.Commercial);
        ChkLoggia.IsEnabled = !noOptions;
        ChkBalcony.IsEnabled = !noOptions;
        if (noOptions)
        {
            ChkLoggia.IsChecked = false;
            ChkBalcony.IsChecked = false;
        }

        // Для нежилого: жилая/кухня не нужна
        var nonRes = IsNonResidential(cat);
        TxtLiving.IsEnabled = !nonRes;
        TxtKitchen.IsEnabled = !nonRes;
        if (nonRes)
        {
            TxtLiving.Text = "0";
            TxtKitchen.Text = "0";
        }
    }

    private void BtnOk_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtDistrict.Text))
        {
            MessageBox.Show("Заполните поле: Район.");
            TxtDistrict.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtAddress.Text))
        {
            MessageBox.Show("Заполните поле: Адрес объекта.");
            TxtAddress.Focus();
            return;
        }

        if (!TryParseDouble(TxtTotal.Text, out var total) || total <= 0)
        {
            MessageBox.Show("Площадь общая должна быть больше 0.");
            TxtTotal.Focus();
            return;
        }

        if (!TryParseDecimal(TxtPrice.Text, out var price) || price <= 0)
        {
            MessageBox.Show("Цена должна быть больше 0.");
            TxtPrice.Focus();
            return;
        }

        var rooms = TryParseInt(TxtRooms.Text, 1);
        rooms = Math.Clamp(rooms, 1, 20);

        var type = ((ComboItem<OfferType>)CbType.SelectedItem!).Value;
        var cat = ((ComboItem<PropertyCategory>)CbCategory.SelectedItem!).Value;

        // Floor: обязателен только для квартиры, 0 запрещён
        int? floor = null;

        if (cat == PropertyCategory.Apartment)
        {
            if (!int.TryParse(TxtFloor.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var fl) || fl <= 0)
            {
                MessageBox.Show("Для категории «Квартира» поле «Этаж» обязательно и должно быть больше 0.");
                TxtFloor.Focus();
                return;
            }

            floor = Math.Clamp(fl, 1, 200);
        }
        else
        {
            // Для остальных категорий этаж не обязателен,
            // но если пользователь ввёл — проверяем > 0
            if (!string.IsNullOrWhiteSpace(TxtFloor.Text))
            {
                var fl = TryParseInt(TxtFloor.Text, 0);
                if (fl <= 0)
                {
                    MessageBox.Show("Этаж должен быть больше 0.");
                    TxtFloor.Focus();
                    return;
                }
                floor = Math.Clamp(fl, 1, 200);
            }
        }

        // На всякий случай: для Land принудительно null
        if (cat == PropertyCategory.Land)
            floor = null;

        Result = _edit ?? new PropertyOffer();
        Result.Type = type;
        Result.Category = cat;
        Result.District = TxtDistrict.Text.Trim();
        Result.Address = TxtAddress.Text.Trim();
        Result.Rooms = rooms;
        Result.Floor = floor;
        Result.TotalArea = total;

        if (IsNonResidential(cat))
        {
            Result.LivingArea = 0;
            Result.KitchenArea = 0;
        }
        else
        {
            Result.LivingArea = TryParseDouble(TxtLiving.Text, out var liv) ? Math.Max(0, liv) : 0;
            Result.KitchenArea = TryParseDouble(TxtKitchen.Text, out var kit) ? Math.Max(0, kit) : 0;
        }

        if (cat == PropertyCategory.Land || cat == PropertyCategory.Commercial)
        {
            Result.HasLoggia = false;
            Result.HasBalcony = false;
        }
        else
        {
            Result.HasLoggia = ChkLoggia.IsChecked == true;
            Result.HasBalcony = ChkBalcony.IsChecked == true;
        }

        Result.Price = price;
        Result.HouseDescription = TxtDescription.Text?.Trim() ?? "";
        Result.Conditions = TxtConditions.Text?.Trim() ?? "";

        DialogResult = true;
        Close();
    }
}
