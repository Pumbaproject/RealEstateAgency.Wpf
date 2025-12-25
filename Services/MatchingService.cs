using RealEstateAgency.Models;

namespace RealEstateAgency.Services;

public class MatchingService
{
    public List<PropertyOffer> Match(PropertyRequest req, IEnumerable<PropertyOffer> offers)
    {


        bool TypeMatches(PropertyRequest r, PropertyOffer o)
        {
            if (r.Type == RequestType.Rent)
                return o.Type == OfferType.Rent;

   
            return o.Type == OfferType.Sale;
        }

        return offers
            .Where(o => TypeMatches(req, o))
            .Where(o => o.Category == req.Category)
            .Where(o => string.IsNullOrWhiteSpace(req.District) ||
                        o.District.Equals(req.District, StringComparison.OrdinalIgnoreCase))
            .Where(o => o.Rooms == req.Rooms)
            .Where(o => req.Floor is null || o.Floor == req.Floor)
            .Where(o => o.Price <= req.MaxPrice)
            .Where(o => req.TotalArea <= 0
                ? true
                : (o.TotalArea >= req.TotalArea * 0.8 && o.TotalArea <= req.TotalArea * 1.2))
            .ToList();
    }
}
