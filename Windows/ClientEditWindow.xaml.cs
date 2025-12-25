using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using RealEstateAgency.Models;

namespace RealEstateAgency.Wpf.Windows;

public partial class ClientEditWindow : Window
{
    public Client? Result { get; private set; }

    private readonly Client? _edit;
    private readonly List<Client> _existing;

    public ClientEditWindow(List<Client> existing, Client? edit)
    {
        InitializeComponent();

        _existing = existing ?? new List<Client>();
        _edit = edit;
        Title = edit is null ? "Добавить клиента" : "Редактировать клиента";

        if (edit is not null)
        {
            TxtName.Text = edit.FullName;
            TxtPhone.Text = edit.Phone;
            TxtAddress.Text = edit.Address;
            TxtReceipt.Text = edit.RegistrationReceiptNo;
        }
        else
        {
            // при создании нового клиента рег.номер генерируется автоматически по порядку
            TxtReceipt.Text = GenerateNextReceiptNo(_existing);
        }

        // регистрационный номер — идентификатор, его лучше не менять вручную
        TxtReceipt.IsReadOnly = true;

        TxtName.Focus();
    }

    private static string GenerateNextReceiptNo(IEnumerable<Client> clients)
    {
        var max = 0;
        foreach (var c in clients)
        {
            if (string.IsNullOrWhiteSpace(c.RegistrationReceiptNo))
                continue;
            if (int.TryParse(c.RegistrationReceiptNo, out var n) && n > max)
                max = n;
        }

        // 000001, 000002 ...
        return (max + 1).ToString("D6");
    }

    //фио
    private static bool IsNameCharAllowed(char ch)
        => char.IsLetter(ch) || ch == ' ' || ch == '-' || ch == '’' || ch == '\'';

    private void TxtName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !IsNameCharAllowed(ch));

    private void TxtName_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!e.DataObject.GetDataPresent(DataFormats.Text)) { e.CancelCommand(); return; }
        var text = (string)e.DataObject.GetData(DataFormats.Text)!;
        if (string.IsNullOrEmpty(text) || text.Any(ch => !IsNameCharAllowed(ch)))
            e.CancelCommand();
    }

    // телефон
    private void TxtPhone_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        //+ только первым символом и цифры
        foreach (var ch in e.Text)
        {
            if (char.IsDigit(ch)) continue;
            if (ch == '+' && TxtPhone.CaretIndex == 0 && !TxtPhone.Text.Contains('+')) continue;
            e.Handled = true;
            return;
        }
    }

    private void TxtPhone_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!e.DataObject.GetDataPresent(DataFormats.Text)) { e.CancelCommand(); return; }
        var text = ((string)e.DataObject.GetData(DataFormats.Text)!).Trim();
        //проверка
        if (!Regex.IsMatch(text, @"^\+\d{11}$"))
            e.CancelCommand();
    }

    //рег. номер
    private void TxtReceipt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        => e.Handled = e.Text.Any(ch => !char.IsDigit(ch));

    private void TxtReceipt_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!e.DataObject.GetDataPresent(DataFormats.Text)) { e.CancelCommand(); return; }
        var text = (string)e.DataObject.GetData(DataFormats.Text)!;
        if (string.IsNullOrEmpty(text) || text.Any(ch => !char.IsDigit(ch)))
            e.CancelCommand();
    }

    private void BtnOk_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtName.Text))
        {
            MessageBox.Show("Заполни ФИО.");
            TxtName.Focus();
            return;
        }

        var phone = TxtPhone.Text.Trim();
        if (!Regex.IsMatch(phone, @"^\+\d{11}$"))
        {
            MessageBox.Show("Телефон должен быть в формате: + и 11 цифр (например +79991234567).");
            TxtPhone.Focus();
            return;
        }

        var receipt = TxtReceipt.Text.Trim();
        if (!Regex.IsMatch(receipt, @"^\d{6}$"))
        {
            MessageBox.Show("Регистрационный номер должен содержать ровно 6 цифр.");
            TxtReceipt.Focus();
            return;
        }

        // уникальность рег. номера среди всех клиентов
        // при редактировании разрешаем текущий номер, но запрещаем совпадение с чужим
        var editId = _edit?.Id;
        var receiptTaken = _existing.Any(c => c.RegistrationReceiptNo == receipt && c.Id != editId);
        if (receiptTaken)
        {
            MessageBox.Show("Такой регистрационный номер уже существует. Он должен быть уникальным.");
            return;
        }

        Result = _edit ?? new Client();
        Result.FullName = TxtName.Text.Trim();
        Result.Phone = phone;
        Result.Address = TxtAddress.Text.Trim();
        Result.RegistrationReceiptNo = receipt;

        DialogResult = true;
    }
}
