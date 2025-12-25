using System.Text;
using System.Windows;
using RealEstateAgency.Models;
using RealEstateAgency.Services;

namespace RealEstateAgency.Wpf.Windows;

public partial class ReportsWindow : Window
{
    private readonly List<PropertyRequest> _requests;
    private readonly List<PropertyOffer> _offers;
    private readonly List<Deal> _deals;
    private readonly ReportService _reports = new();

    public ReportsWindow(List<PropertyRequest> requests, List<PropertyOffer> offers, List<Deal> deals)
    {
        InitializeComponent();

        _requests = requests;
        _offers = offers;
        _deals = deals;

        var now = DateTime.Now;
        var aFrom = new DateTime(now.Year, now.Month, 1);
        var aTo = aFrom.AddMonths(1).AddDays(-1);
        var bFrom = aFrom.AddMonths(-1);
        var bTo = aFrom.AddDays(-1);

        DtAFrom.SelectedDate = aFrom;
        DtATo.SelectedDate = aTo;
        DtBFrom.SelectedDate = bFrom;
        DtBTo.SelectedDate = bTo;

        RefreshReport();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e) => RefreshReport();
    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

    private void AnyDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        => RefreshReport();

    private static string CatToRu(PropertyCategory cat) => cat switch
    {
        PropertyCategory.Room => "Комната",
        PropertyCategory.Apartment => "Квартира",
        PropertyCategory.House => "Дом",
        PropertyCategory.Commercial => "Коммерческая недвижимость",
        _ => cat.ToString()
    };

    private void RefreshReport()
    {
        //заявки RequestType (Rent/Buy/Sell)
        var rentReq = _reports.MostPopularRequestCategory(_requests, RequestType.Rent);
        var sellReq = _reports.MostPopularRequestCategory(_requests, RequestType.Sell);

        // предложения OfferType (Rent/Sale)
        var rentOff = _reports.MostPopularOfferCategory(_offers, OfferType.Rent);
        var saleOff = _reports.MostPopularOfferCategory(_offers, OfferType.Sale);

        var aFrom = (DtAFrom.SelectedDate ?? DateTime.Today).Date;
        var aTo = (DtATo.SelectedDate ?? DateTime.Today).Date;
        var bFrom = (DtBFrom.SelectedDate ?? DateTime.Today).Date;
        var bTo = (DtBTo.SelectedDate ?? DateTime.Today).Date;

        if (aTo < aFrom) (aFrom, aTo) = (aTo, aFrom);
        if (bTo < bFrom) (bFrom, bTo) = (bTo, bFrom);

        var profitA = _reports.ProfitForPeriod(_deals, aFrom, aTo);
        var profitB = _reports.ProfitForPeriod(_deals, bFrom, bTo);
        var diff = profitA - profitB;

        string RuOrNoData(PropertyCategory? c) => c is null ? "нет данных" : CatToRu(c.Value);

        var sb = new StringBuilder();
        sb.AppendLine("ОТЧЁТЫ (вариант 36)");
        sb.AppendLine();
        sb.AppendLine("Популярная категория (СПРОС / заявки):");
        sb.AppendLine($"  Аренда : {RuOrNoData(rentReq)}");
        sb.AppendLine($"  Продажа: {RuOrNoData(sellReq)}");
        sb.AppendLine();
        sb.AppendLine("Популярная категория (ПРЕДЛОЖЕНИЯ):");
        sb.AppendLine($"  Аренда : {RuOrNoData(rentOff)}");
        sb.AppendLine($"  Продажа: {RuOrNoData(saleOff)}");
        sb.AppendLine();
        sb.AppendLine($"Прибыль фирмы (сумма комиссий 2%) за период A {aFrom:dd.MM.yyyy} — {aTo:dd.MM.yyyy}:");
        sb.AppendLine($"  {profitA:N2} руб.");
        sb.AppendLine();
        sb.AppendLine($"Прибыль фирмы за период B {bFrom:dd.MM.yyyy} — {bTo:dd.MM.yyyy}:");
        sb.AppendLine($"  {profitB:N2} руб.");
        sb.AppendLine();
        sb.AppendLine("Разница (A - B):");
        sb.AppendLine($"  {diff:N2} руб.");
        sb.AppendLine();
        sb.AppendLine($"Сделок всего: {_deals.Count}");

        TxtReport.Text = sb.ToString();
    }
}
