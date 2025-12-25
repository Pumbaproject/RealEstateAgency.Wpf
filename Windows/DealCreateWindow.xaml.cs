using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Windows;

public partial class DealCreateWindow : Window
{
    public Deal? Result { get; private set; }

    private readonly List<Client> _clients;
    private readonly List<PropertyOffer> _offers;

    public DealCreateWindow(List<Client> clients, List<PropertyOffer> offers)
    {
        InitializeComponent();

        _clients = clients;
        _offers = offers;

        // клиенты
        CbClient.ItemsSource = _clients;
        CbClient.DisplayMemberPath = nameof(Client.FullName);
        CbClient.SelectedValuePath = nameof(Client.Id);
        CbClient.SelectedIndex = _clients.Count > 0 ? 0 : -1;

        // предложения
        CbOffer.ItemsSource = _offers;
        CbOffer.DisplayMemberPath = nameof(PropertyOffer.Address);
        CbOffer.SelectedValuePath = nameof(PropertyOffer.Id);
        CbOffer.SelectedIndex = _offers.Count > 0 ? 0 : -1;

        // сумма сделки = цена выбранного предложения
        if (_offers.Count > 0)
            TxtAmount.Text = _offers[0].Price.ToString(CultureInfo.CurrentCulture);
        else
            TxtAmount.Text = "0";

        UpdateFee();
    }

    private void CbOffer_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CbOffer.SelectedItem is PropertyOffer o)
            TxtAmount.Text = o.Price.ToString(CultureInfo.CurrentCulture);

        UpdateFee();
    }

    private void TxtAmount_TextChanged(object sender, TextChangedEventArgs e) => UpdateFee();

    private void DigitsOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !char.IsDigit(ch));

    private void UpdateFee()
    {
        var amount = TryParseDecimal(TxtAmount.Text, 0);
        LblFee.Text = Deal.CalcFee(amount).ToString(CultureInfo.CurrentCulture);
    }

    private void BtnOk_Click(object sender, RoutedEventArgs e)
    {
        if (CbClient.SelectedValue is null)
        {
            MessageBox.Show("Выберите клиента.");
            return;
        }

        if (CbOffer.SelectedValue is null)
        {
            MessageBox.Show("Выберите предложение.");
            return;
        }

        var amount = TryParseDecimal(TxtAmount.Text, 0);
        if (amount <= 0)
        {
            MessageBox.Show("Сумма сделки должна быть больше 0.");
            TxtAmount.Focus();
            return;
        }

        var clientId = (Guid)CbClient.SelectedValue;
        var offerId = (Guid)CbOffer.SelectedValue;

        Result = new Deal
        {
            ClientId = clientId,
            OfferId = offerId,
            DealAmount = amount,
            AgencyFee = Deal.CalcFee(amount),
            DealDate = DateTime.Now
        };

        DialogResult = true;
    }

    private static decimal TryParseDecimal(string? text, decimal defaultValue)
        => decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v) ? v : defaultValue;
}
