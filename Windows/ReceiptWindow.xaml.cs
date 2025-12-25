using RealEstateAgency.Models;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace RealEstateAgency.Wpf.Windows;

public partial class ReceiptWindow : Window
{
    private readonly Client _client;

    public ReceiptWindow(Client client)
    {
        InitializeComponent();

        _client = client;

        // по умолчанию (можно поменять)
        TxtFee.Text = "1000";

        BuildReceiptText();
    }

    private void TxtFee_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        => BuildReceiptText();

    private void DigitsOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !char.IsDigit(ch));

    private void BuildReceiptText()
    {
        var fee = TryParseDecimal(TxtFee.Text, 1000m);

        var sb = new StringBuilder();
        sb.AppendLine("ПРИХОДНЫЙ ОРДЕР (КВИТАНЦИЯ)");
        sb.AppendLine("Риэлтерская фирма «Real Estate Agency»");
        sb.AppendLine(new string('-', 60));
        sb.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine();
        sb.AppendLine("Плательщик:");
        sb.AppendLine($"  ФИО: {_client.FullName}");
        sb.AppendLine($"  Телефон: {_client.Phone}");
        sb.AppendLine($"  Адрес: {_client.Address}");
        sb.AppendLine();
        sb.AppendLine($"Регистрационный номер: {_client.RegistrationReceiptNo}");
        sb.AppendLine($"Регистрация в системе: {_client.CreatedAt:dd.MM.yyyy HH:mm}");
        sb.AppendLine();
        sb.AppendLine("Назначение платежа:");
        sb.AppendLine("  Регистрационный взнос за постановку на обслуживание.");
        sb.AppendLine();
        sb.AppendLine($"Сумма: {fee.ToString("N2", CultureInfo.CurrentCulture)} руб.");
        sb.AppendLine(new string('-', 60));
        sb.AppendLine("Подпись оператора: ____________________");
        sb.AppendLine("Подпись клиента:   ____________________");

        TxtReceipt.Text = sb.ToString();
    }

    private void BtnCopy_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(TxtReceipt.Text);
        MessageBox.Show("Текст квитанции скопирован в буфер обмена.");
    }

    private void BtnPrint_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new PrintDialog();
        if (dlg.ShowDialog() != true) return;

 
        var doc = new FlowDocument(new Paragraph(new Run(TxtReceipt.Text)))
        {
            PagePadding = new Thickness(40),
            ColumnWidth = double.PositiveInfinity, // без колонок
            FontFamily = TxtReceipt.FontFamily,
            FontSize = TxtReceipt.FontSize
        };

        doc.PageHeight = dlg.PrintableAreaHeight;
        doc.PageWidth = dlg.PrintableAreaWidth;

        dlg.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Квитанция (регистрационный взнос)");
    }

    private static decimal TryParseDecimal(string? text, decimal defaultValue)
        => decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var v) ? v : defaultValue;
}
