using RealEstateAgency.Models;

namespace RealEstateAgency.Services;

public class ReportService
{
    //популярная категория по заявкам для конкретного типа заявки
    public PropertyCategory? MostPopularRequestCategory(IEnumerable<PropertyRequest> reqs, RequestType type)
    {
        var g = reqs.Where(r => r.Type == type)
                    .GroupBy(r => r.Category)
                    .OrderByDescending(x => x.Count())
                    .FirstOrDefault();
        return g?.Key;
    }

    //популярная категория по предложениям для конкретного типа предложения
    public PropertyCategory? MostPopularOfferCategory(IEnumerable<PropertyOffer> offers, OfferType type)
    {
        var g = offers.Where(o => o.Type == type)
                      .GroupBy(o => o.Category)
                      .OrderByDescending(x => x.Count())
                      .FirstOrDefault();
        return g?.Key;
    }

    public decimal ProfitForPeriod(IEnumerable<Deal> deals, DateTime from, DateTime to)
    {
        var f = from.Date;
        var t = to.Date;
        return deals.Where(d => d.DealDate.Date >= f && d.DealDate.Date <= t)
                    .Sum(d => d.AgencyFee);
    }
}
