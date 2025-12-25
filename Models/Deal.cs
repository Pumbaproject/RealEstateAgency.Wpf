namespace RealEstateAgency.Models;

public class Deal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public Guid OfferId { get; set; }

    public DateTime DealDate { get; set; } = DateTime.Now;

    public decimal DealAmount { get; set; }
    public decimal AgencyFee { get; set; }

    public static decimal CalcFee(decimal amount) => Math.Round(amount * 0.02m, 2);
}
