using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RealEstateAgency.Models;
using RealEstateAgency.Services;
using RealEstateAgency.Wpf.Windows;

namespace RealEstateAgency.Wpf;

public partial class MainWindow : Window
{
    private readonly JsonStorage _storage = new();
    private readonly MatchingService _matching = new();

    private List<Client> _clients = new();
    private List<PropertyRequest> _requests = new();
    private List<PropertyOffer> _offers = new();
    private List<Deal> _deals = new();

    public MainWindow()
    {
        InitializeComponent();

        //Клиенты в старте
        MainTabs.SelectedIndex = 0;

        LoadAll();
        RefreshAll();

        //подсветка навигации в старте
        UpdateTopNav();
    }

    //кнопки шапки
    private void NavTab_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button b && int.TryParse(b.Tag?.ToString(), out var idx))
        {
            MainTabs.SelectedIndex = idx;
            UpdateTopNav();
        }
    }

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateTopNav();
    }

    private void UpdateTopNav()
    {
        // если окно ещё не полностью прогрузилось
        if (BtnNavClients is null || BtnNavRequests is null || BtnNavOffers is null || BtnNavDeals is null)
            return;

        void Set(Button btn, bool active)
        {
            btn.Style = (Style)FindResource(active ? "TopNavButtonActive" : "TopNavButton");
        }

        var i = MainTabs?.SelectedIndex ?? 0;

        Set(BtnNavClients, i == 0);
        Set(BtnNavRequests, i == 1);
        Set(BtnNavOffers, i == 2);
        Set(BtnNavDeals, i == 3);
    }

    private void LoadAll()
    {
        _clients = _storage.Load<Client>(AppPaths.Clients);
        _requests = _storage.Load<PropertyRequest>(AppPaths.Requests);
        _offers = _storage.Load<PropertyOffer>(AppPaths.Offers);
        _deals = _storage.Load<Deal>(AppPaths.Deals);
    }

    private void SaveAll()
    {
        _storage.Save(AppPaths.Clients, _clients);
        _storage.Save(AppPaths.Requests, _requests);
        _storage.Save(AppPaths.Offers, _offers);
        _storage.Save(AppPaths.Deals, _deals);
    }

    private void RefreshAll()
    {
        RefreshClientsGrid();
        RefreshRequestsGrid();

        OffersGrid.ItemsSource = null;
        OffersGrid.ItemsSource = _offers.ToList();

        RefreshDealsGrid();
    }

    // архив клиентов
    private static bool IsArchived(Client c)
    {
        return (DateTime.Now - c.CreatedAt).TotalDays > 365;
    }

    private void RefreshClientsGrid()
    {
        ClientsGrid.ItemsSource = null;

        IEnumerable<Client> clients = _clients;

        //если нет чекбокса, показывать только активных
        if (ChkShowArchivedClients?.IsChecked != true)
            clients = clients.Where(c => !IsArchived(c));

        ClientsGrid.ItemsSource = clients
            .OrderByDescending(c => c.CreatedAt)
            .ToList();
    }

    private void ChkShowArchivedClients_Changed(object sender, RoutedEventArgs e)
    {
        RefreshClientsGrid();
    }

    //вспом. модель для таблицы заявок чтобы показывать ФИО
    private sealed class RequestRow
    {
        public Guid Id { get; set; }

        public string ClientName { get; set; } = "";

        public RequestType Type { get; set; }

        public PropertyCategory Category { get; set; }
        public bool IsSpecial { get; set; }

        public string District { get; set; } = "";
        public int Rooms { get; set; }
        public int? Floor { get; set; }

        public double TotalArea { get; set; }
        public double LivingArea { get; set; }
        public double KitchenArea { get; set; }

        public bool HasLoggia { get; set; }
        public bool HasBalcony { get; set; }

        public decimal MaxPrice { get; set; }

        public string HouseDescription { get; set; } = "";
        public string DesiredAddress { get; set; } = "";

        public string Conditions { get; set; } = "";

        public PropertyRequest Source { get; set; } = null!;
    }

    private void RefreshRequestsGrid()
    {
        RequestsGrid.ItemsSource = null;

        var rows = _requests
            .OrderByDescending(r => r.IsSpecial)
            .ThenBy(r => r.Id)
            .Select(r =>
            {
                var client = _clients.FirstOrDefault(c => c.Id == r.ClientId);

                return new RequestRow
                {
                    Id = r.Id,
                    ClientName = client?.FullName ?? "(клиент удалён)",

                    Type = r.Type,
                    Category = r.Category,
                    IsSpecial = r.IsSpecial,

                    District = r.District,
                    Rooms = r.Rooms,
                    Floor = r.Floor,

                    TotalArea = r.TotalArea,
                    LivingArea = r.LivingArea,
                    KitchenArea = r.KitchenArea,

                    HasLoggia = r.HasLoggia,
                    HasBalcony = r.HasBalcony,

                    MaxPrice = r.MaxPrice,

                    HouseDescription = r.HouseDescription,
                    DesiredAddress = r.DesiredAddress,

                    Conditions = r.Conditions,

                    Source = r
                };
            })
            .ToList();

        RequestsGrid.ItemsSource = rows;
    }

    //вспом. модель для таблицы сделок 
    private sealed class DealRow
    {
        public Guid Id { get; set; }
        public string ClientName { get; set; } = "";
        public string OfferAddress { get; set; } = "";
        public decimal DealAmount { get; set; }
        public decimal AgencyFee { get; set; }
        public DateTime DealDate { get; set; }
    }

    private void RefreshDealsGrid()
    {
        DealsGrid.ItemsSource = null;

        var rows = _deals
            .OrderByDescending(d => d.DealDate)
            .Select(d =>
            {
                var client = _clients.FirstOrDefault(c => c.Id == d.ClientId);
                var offer = _offers.FirstOrDefault(o => o.Id == d.OfferId);

                return new DealRow
                {
                    Id = d.Id,
                    ClientName = client?.FullName ?? "(клиент удалён)",
                    OfferAddress = offer?.Address ?? "(объект удалён)",
                    DealAmount = d.DealAmount,
                    AgencyFee = d.AgencyFee,
                    DealDate = d.DealDate
                };
            })
            .ToList();

        DealsGrid.ItemsSource = rows;
    }

    //clients
    private void BtnAddClient_Click(object sender, RoutedEventArgs e)
    {
        var w = new ClientEditWindow(_clients, null) { Owner = this };
        if (w.ShowDialog() == true && w.Result is not null)
        {
            _clients.Add(w.Result);
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnEditClient_Click(object sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is not Client selected) return;

        var w = new ClientEditWindow(_clients, selected) { Owner = this };
        if (w.ShowDialog() == true)
        {
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnDeleteClient_Click(object sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is not Client selected) return;

        if (MessageBox.Show("Удалить клиента?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _clients.RemoveAll(c => c.Id == selected.Id);
        SaveAll();
        RefreshAll();
    }

    private void BtnReceipt_Click(object sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is not Client selected)
        {
            MessageBox.Show("Выберите клиента в таблице.");
            return;
        }

        var w = new ReceiptWindow(selected) { Owner = this };
        w.ShowDialog();
    }

    //requests
    private void BtnAddRequest_Click(object sender, RoutedEventArgs e)
    {
        var w = new RequestEditWindow(_clients, null) { Owner = this };
        if (w.ShowDialog() == true && w.Result is not null)
        {
            _requests.Add(w.Result);
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnEditRequest_Click(object sender, RoutedEventArgs e)
    {
        if (RequestsGrid.SelectedItem is not RequestRow row) return;

        var w = new RequestEditWindow(_clients, row.Source) { Owner = this };
        if (w.ShowDialog() == true)
        {
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnDeleteRequest_Click(object sender, RoutedEventArgs e)
    {
        if (RequestsGrid.SelectedItem is not RequestRow row) return;

        if (MessageBox.Show("Удалить заявку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _requests.RemoveAll(r => r.Id == row.Source.Id);
        SaveAll();
        RefreshAll();
    }

    private void BtnMatchRequest_Click(object sender, RoutedEventArgs e)
    {
        if (RequestsGrid.SelectedItem is not RequestRow row)
        {
            MessageBox.Show("Выберите заявку в таблице и нажмите «Подбор».");
            return;
        }

        var selected = row.Source;
        var matches = _matching.Match(selected, _offers);

        if (matches.Count == 0)
        {
            MessageBox.Show("Подходящих предложений не найдено.");
            return;
        }

        var w = new MatchOffersWindow(selected, matches) { Owner = this };
        w.ShowDialog();
    }

    //offers
    private void BtnAddOffer_Click(object sender, RoutedEventArgs e)
    {
        var w = new OfferEditWindow(null) { Owner = this };
        if (w.ShowDialog() == true && w.Result is not null)
        {
            _offers.Add(w.Result);
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnEditOffer_Click(object sender, RoutedEventArgs e)
    {
        if (OffersGrid.SelectedItem is not PropertyOffer selected) return;

        var w = new OfferEditWindow(selected) { Owner = this };
        if (w.ShowDialog() == true)
        {
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnDeleteOffer_Click(object sender, RoutedEventArgs e)
    {
        if (OffersGrid.SelectedItem is not PropertyOffer selected) return;

        if (MessageBox.Show("Удалить предложение?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _offers.RemoveAll(o => o.Id == selected.Id);
        SaveAll();
        RefreshAll();
    }

    //deals
    private void BtnCreateDeal_Click(object sender, RoutedEventArgs e)
    {
        var w = new DealCreateWindow(_clients, _offers) { Owner = this };
        if (w.ShowDialog() == true && w.Result is not null)
        {
            _deals.Add(w.Result);
            SaveAll();
            RefreshAll();
        }
    }

    private void BtnDeleteDeal_Click(object sender, RoutedEventArgs e)
    {
        if (DealsGrid.SelectedItem is not DealRow row) return;

        if (MessageBox.Show("Удалить сделку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _deals.RemoveAll(d => d.Id == row.Id);
        SaveAll();
        RefreshAll();
    }

    private void BtnReports_Click(object sender, RoutedEventArgs e)
    {
        var w = new ReportsWindow(_requests, _offers, _deals) { Owner = this };
        w.ShowDialog();
    }
}
