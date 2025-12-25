namespace RealEstateAgency.Models;

public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string RegistrationReceiptNo { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public override string ToString() => $"{FullName} ({Phone})";
}
