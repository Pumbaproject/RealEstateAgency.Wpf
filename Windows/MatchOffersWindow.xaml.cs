using System.Windows;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Windows;

public partial class MatchOffersWindow : Window
{
    private readonly List<PropertyOffer> _offers;

    public PropertyOffer? SelectedOffer { get; private set; }

    public MatchOffersWindow(PropertyRequest req, List<PropertyOffer> offers)
    {
        InitializeComponent();

        _offers = offers;

        TxtInfo.Text = $"Найдено предложений: {_offers.Count}";
        OffersGrid.ItemsSource = _offers;
    }

    private void BtnCreateDeal_Click(object sender, RoutedEventArgs e)
    {
        if (OffersGrid.SelectedItem is not PropertyOffer selected)
        {
            MessageBox.Show("Выбери предложение в таблице.");
            return;
        }

        SelectedOffer = selected;
        DialogResult = true;
    }
}
