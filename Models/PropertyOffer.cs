namespace RealEstateAgency.Models;

public class PropertyOffer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public OfferType Type { get; set; }

    public PropertyCategory Category { get; set; }

    public string District { get; set; } = "";
    public string Address { get; set; } = "";

    public int Rooms { get; set; }
    public int? Floor { get; set; }

    public double TotalArea { get; set; }
    public double LivingArea { get; set; }
    public double KitchenArea { get; set; }

    public bool HasLoggia { get; set; }
    public bool HasBalcony { get; set; }

    public decimal Price { get; set; }

    public string HouseDescription { get; set; } = "";

    public string Conditions { get; set; } = "";
}
