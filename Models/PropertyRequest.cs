namespace RealEstateAgency.Models;

public class PropertyRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClientId { get; set; }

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
}
