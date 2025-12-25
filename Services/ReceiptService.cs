using RealEstateAgency.Models;

namespace RealEstateAgency.Services;

public static class ReceiptService
{
    public static string BuildRegistrationReceipt(Client c)
    {
        return
$@"Квитанция (приходный ордер) о регистрационном взносе
Дата: {DateTime.Now:dd.MM.yyyy HH:mm}

Клиент: {c.FullName}
Телефон: {c.Phone}
Адрес: {c.Address}
Регистрационный номер / № квитанции: {c.RegistrationReceiptNo}

Подпись: _____________________";
    }
}
