using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Windows;

public partial class RequestEditWindow : Window
{
    public PropertyRequest? Result { get; private set; }

    private readonly List<Client> _clients;
    private readonly PropertyRequest? _edit;

    private sealed class ComboItem<T>
    {
        public string Text { get; }
        public T Value { get; }
        public ComboItem(string text, T value) { Text = text; Value = value; }
        public override string ToString() => Text;
    }

    private static List<ComboItem<RequestType>> RequestTypeItems() => new()
    {
        new ComboItem<RequestType>("Аренда", RequestType.Rent),
        new ComboItem<RequestType>("Покупка", RequestType.Buy),
        new ComboItem<RequestType>("Продажа", RequestType.Sell),
    };

    private static List<ComboItem<PropertyCategory>> CategoryItems()
    {
        var allowed = new[]
        {
            PropertyCategory.Apartment,
            PropertyCategory.House,
            PropertyCategory.Land,
            PropertyCategory.Commercial,
            PropertyCategory.Other
        };

        var list = new List<ComboItem<PropertyCategory>>();
        foreach (var c in allowed)
            list.Add(new ComboItem<PropertyCategory>(CategoryRu(c), c));
        return list;
    }

    private static string CategoryRu(PropertyCategory c) => c switch
    {
        PropertyCategory.Apartment => "Квартира",
        PropertyCategory.House => "Дом",
        PropertyCategory.Land => "Земельный участок",
        PropertyCategory.Commercial => "Коммерческая недвижимость",
        PropertyCategory.Other => "Другое",
        _ => c.ToString()
    };

    private static bool IsNonResidential(PropertyCategory c)
        => c == PropertyCategory.Land || c == PropertyCategory.Commercial;

    public RequestEditWindow(List<Client> clients, PropertyRequest? edit)
    {
        InitializeComponent();

        _clients = clients;
        _edit = edit;

        Title = edit is null ? "Добавить заявку" : "Редактировать заявку";

        CbClient.ItemsSource = _clients;
        CbClient.DisplayMemberPath = nameof(Client.FullName);
        CbClient.SelectedValuePath = nameof(Client.Id);

        var typeItems = RequestTypeItems();
        CbType.ItemsSource = typeItems;
        CbType.DisplayMemberPath = nameof(ComboItem<RequestType>.Text);

        var catItems = CategoryItems();
        CbCategory.ItemsSource = catItems;
        CbCategory.DisplayMemberPath = nameof(ComboItem<PropertyCategory>.Text);

        // дефолты
        TxtRooms.Text = "1";
        TxtFloor.Text = "1";
        TxtTotal.Text = "30";
        TxtLiving.Text = "18";
        TxtKitchen.Text = "8";
        TxtMaxPrice.Text = "50000";

        if (edit is not null)
        {
            CbClient.SelectedValue = edit.ClientId;

            var idxType = typeItems.FindIndex(x => Equals(x.Value, edit.Type));
            CbType.SelectedIndex = idxType >= 0 ? idxType : 0;

            var idxCat = catItems.FindIndex(x => Equals(x.Value, edit.Category));
            CbCategory.SelectedIndex = idxCat >= 0 ? idxCat : 0;

            ChkSpecial.IsChecked = edit.IsSpecial;

            TxtDistrict.Text = edit.District;
            TxtRooms.Text = Math.Max(1, edit.Rooms).ToString(CultureInfo.CurrentCulture);

            if (edit.Floor is null)
            {
                ChkNoFloor.IsChecked = true;
                TxtFloor.IsEnabled = false;
                TxtFloor.Text = "1";
            }
            else
            {
                TxtFloor.Text = Math.Max(1, edit.Floor.Value).ToString(CultureInfo.CurrentCulture);
            }

            TxtTotal.Text = edit.TotalArea.ToString(CultureInfo.CurrentCulture);
            TxtLiving.Text = edit.LivingArea.ToString(CultureInfo.CurrentCulture);
            TxtKitchen.Text = edit.KitchenArea.ToString(CultureInfo.CurrentCulture);

            ChkLoggia.IsChecked = edit.HasLoggia;
            ChkBalcony.IsChecked = edit.HasBalcony;

            TxtMaxPrice.Text = edit.MaxPrice.ToString(CultureInfo.CurrentCulture);

            TxtDescription.Text = edit.HouseDescription;
            TxtDesiredAddress.Text = edit.DesiredAddress;

            TxtConditions.Text = edit.Conditions;
        }
        else
        {
            CbClient.SelectedIndex = _clients.Count > 0 ? 0 : -1;
            CbType.SelectedIndex = 0;
            CbCategory.SelectedIndex = 0;
        }

        ApplyCategoryRules();
        TxtDistrict.Focus();
    }

    //район без цифр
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

    private void ChkNoFloor_Checked(object sender, RoutedEventArgs e) => TxtFloor.IsEnabled = false;
    private void ChkNoFloor_Unchecked(object sender, RoutedEventArgs e) => TxtFloor.IsEnabled = true;

    private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyCategoryRules();

    private void ApplyCategoryRules()
    {
        if (CbCategory.SelectedItem is not ComboItem<PropertyCategory> item) return;

        var cat = item.Value;

        //земля 
        var isLand = cat == PropertyCategory.Land;
        if (isLand)
        {
            ChkNoFloor.IsChecked = true;
            ChkNoFloor.IsEnabled = false;
            TxtFloor.IsEnabled = false;
            TxtFloor.Text = "1";
        }
        else
        {
            ChkNoFloor.IsEnabled = true;
            TxtFloor.IsEnabled = (ChkNoFloor.IsChecked != true);
        }

        // запрет для коммерц. и земли Балкон и Лоджия
        var noOptions = (cat == PropertyCategory.Land || cat == PropertyCategory.Commercial);
        ChkLoggia.IsEnabled = !noOptions;
        ChkBalcony.IsEnabled = !noOptions;

        if (noOptions)
        {
            ChkLoggia.IsChecked = false;
            ChkBalcony.IsChecked = false;
        }

        // земля и коммерция Жил. и кухня равны 0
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
        if (CbClient.SelectedValue is null)
        {
            MessageBox.Show("Выберите клиента.");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtDistrict.Text))
        {
            MessageBox.Show("Заполните поле: Район.");
            TxtDistrict.Focus();
            return;
        }

        if (!TryParseDouble(TxtTotal.Text, out var total) || total <= 0)
        {
            MessageBox.Show("Общая площадь должна быть больше 0.");
            TxtTotal.Focus();
            return;
        }

        if (!TryParseDecimal(TxtMaxPrice.Text, out var maxPrice) || maxPrice <= 0)
        {
            MessageBox.Show("Максимальная цена должна быть больше 0.");
            TxtMaxPrice.Focus();
            return;
        }

        var rooms = TryParseInt(TxtRooms.Text, 1);
        rooms = Math.Clamp(rooms, 1, 20);

        int? floor = null;
        if (ChkNoFloor.IsChecked != true)
        {
            if (string.IsNullOrWhiteSpace(TxtFloor.Text))
            {
                MessageBox.Show("Заполните поле: Этаж (или отметьте «Этаж не важен»).");
                TxtFloor.Focus();
                return;
            }

            var fl = TryParseInt(TxtFloor.Text, 0);
            if (fl <= 0)
            {
                MessageBox.Show("Этаж должен быть больше 0.");
                TxtFloor.Focus();
                return;
            }

            fl = Math.Clamp(fl, 1, 200);
            floor = fl;
        }

        var clientId = (Guid)CbClient.SelectedValue;

        var type = ((ComboItem<RequestType>)CbType.SelectedItem!).Value;
        var cat = ((ComboItem<PropertyCategory>)CbCategory.SelectedItem!).Value;

        Result = _edit ?? new PropertyRequest();

        Result.ClientId = clientId;
        Result.Type = type;
        Result.Category = cat;
        Result.IsSpecial = ChkSpecial.IsChecked == true;

        Result.District = TxtDistrict.Text.Trim();
        Result.Rooms = rooms;

        Result.Floor = (cat == PropertyCategory.Land) ? null : floor;

        Result.TotalArea = total;

        if (IsNonResidential(cat))
        {
            Result.LivingArea = 0;
            Result.KitchenArea = 0;
        }
        else
        {
            Result.LivingArea = TryParseDouble(TxtLiving.Text, 0);
            Result.KitchenArea = TryParseDouble(TxtKitchen.Text, 0);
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

        Result.MaxPrice = maxPrice;
        Result.HouseDescription = (TxtDescription.Text ?? "").Trim();
        Result.DesiredAddress = (TxtDesiredAddress.Text ?? "").Trim();

        Result.Conditions = (TxtConditions.Text ?? "").Trim();

        DialogResult = true;
    }

    private static bool TryParseDecimal(string? text, out decimal value)
        => decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value);

    private static bool TryParseDouble(string? text, out double value)
        => double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value);

    private static double TryParseDouble(string? text, double defaultValue)
        => double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v) ? v : defaultValue;

    private static int TryParseInt(string? text, int defaultValue)
        => int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var v) ? v : defaultValue;
}
