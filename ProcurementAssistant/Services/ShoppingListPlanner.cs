using ProcurementAssistant.Models;

namespace ProcurementAssistant.Services;

/// <summary>
/// Decides which supplier sites to visit and what to buy at each one, aiming for
/// the lowest total of goods (after discount) plus travel. The cheapest price for
/// an item also gives its best profit margin, so margin needs no rule of its own.
/// </summary>
public static class ShoppingListPlanner
{
    public static ShoppingList Plan(
        int requestId,
        IReadOnlyList<RequestedItem> items,
        IReadOnlyList<SupplierOffer> offers,
        IReadOnlyList<SiteOpeningHours> openingHours,
        DateTime now,
        decimal costPerMile)
    {
        // The next time each site is open. A site with no opening hours is left out.
        Dictionary<int, (DateTime Opens, DateTime Closes)> visits = [];
        foreach (int siteId in offers.Select(offer => offer.SiteId).Distinct())
        {
            // pass the currentTime + the travel time to the site into NextOpening to see if it will be open when we get there
            if (NextOpening(openingHours.Where(hours => hours.SiteId == siteId), now) is { } visit)
            {
                visits[siteId] = visit;
            }
        }

        // The offers for each item from sites that open in time for it, best price first and then nearest.
        Dictionary<int, List<SupplierOffer>> usableOffers = items.ToDictionary(
            item => item.Id,
            item => PreferUnprintedPrices(offers
                .Where(offer => offer.ItemId == item.Id
                                && visits.TryGetValue(offer.SiteId, out var visit)
                                && visit.Opens.Date <= item.NeededBy.Date)
                .ToList())
                .OrderBy(offer => offer.DiscountedPrice)
                .ThenBy(offer => offer.DistanceMiles)
                .ToList());

        List<ShoppingLine> lines = LinesFor(ChooseSites(items, usableOffers, costPerMile), items, usableOffers);

        List<ShoppingStop> stops = lines
            .GroupBy(line => line.Offer.SiteId)
            .Select(site =>
            {
                SupplierOffer offer = site.First().Offer;
                (DateTime opens, DateTime closes) = visits[site.Key];
                return new ShoppingStop(offer.SupplierName, offer.SiteName, offer.DistanceMiles,
                    TravelCost(offer, costPerMile), opens, closes, site.ToList());
            })
            .OrderBy(stop => stop.Opens.Date)
            .ThenBy(stop => stop.DistanceMiles)
            .ToList();

        List<UnavailableItem> unavailable = items
            .Where(item => usableOffers[item.Id].Count == 0)
            .Select(item => new UnavailableItem(item, offers.Any(offer => offer.ItemId == item.Id)
                ? "No supplier that sells this is open before it is needed."
                : "No supplier has a price for this."))
            .ToList();

        return new ShoppingList(requestId, stops, unavailable);
    }

    /// <summary>
    /// Where offers for an item cost the same, drops those with a retail price printed
    /// on the label if there is one without. This comes before distance is considered.
    /// </summary>
    private static List<SupplierOffer> PreferUnprintedPrices(List<SupplierOffer> itemOffers) =>
        itemOffers
            .Where(offer => !offer.IsRetailPricePrinted
                            || !itemOffers.Any(other => !other.IsRetailPricePrinted
                                                        && other.DiscountedPrice == offer.DiscountedPrice))
            .ToList();

    /// <summary>
    /// Starts with no sites, then keeps adding or removing whichever one site
    /// improves the plan most, until nothing does. Trying every combination would
    /// guarantee the best answer, but the number of them doubles with each site.
    /// </summary>
    private static HashSet<int> ChooseSites(
        IReadOnlyList<RequestedItem> items,
        Dictionary<int, List<SupplierOffer>> usableOffers,
        decimal costPerMile)
    {
        List<int> allSites = usableOffers.Values.SelectMany(offers => offers)
            .Select(offer => offer.SiteId).Distinct().Order().ToList();

        // Compared in order, so finding every item always matters more than saving money.
        (int MissingItems, decimal Cost) Score(HashSet<int> sites)
        {
            List<ShoppingLine> lines = LinesFor(sites, items, usableOffers);
            decimal travel = lines.DistinctBy(line => line.Offer.SiteId).Sum(line => TravelCost(line.Offer, costPerMile));
            return (items.Count - lines.Count, lines.Sum(line => line.Total) + travel);
        }

        HashSet<int> chosen = [];
        while (allSites.Count > 0)
        {
            HashSet<int> best = allSites
                .Select(site => chosen.Contains(site)
                    ? chosen.Where(other => other != site).ToHashSet()
                    : chosen.Append(site).ToHashSet())
                .MinBy(Score)!;

            if (Score(best).CompareTo(Score(chosen)) >= 0)
            {
                break;
            }

            chosen = best;
        }

        return chosen;
    }

    // Buys each item from the best of the given sites, skipping items that none of them can supply.
    private static List<ShoppingLine> LinesFor(
        HashSet<int> sites,
        IReadOnlyList<RequestedItem> items,
        Dictionary<int, List<SupplierOffer>> usableOffers)
    {
        List<ShoppingLine> lines = [];
        foreach (RequestedItem item in items)
        {
            SupplierOffer? offer = usableOffers[item.Id].FirstOrDefault(offer => sites.Contains(offer.SiteId));
            if (offer is not null)
            {
                lines.Add(new ShoppingLine(item, offer));
            }
        }

        return lines;
    }

    // There and back.
    private static decimal TravelCost(SupplierOffer offer, decimal costPerMile) =>
        Math.Round(offer.DistanceMiles * 2 * costPerMile, 2, MidpointRounding.AwayFromZero);

    public static (DateTime Opens, DateTime Closes)? NextOpening(IEnumerable<SiteOpeningHours> siteHours, DateTime now)
    {
        List<SiteOpeningHours> hours = siteHours.ToList();

        // Goes up to the same day next week, for a site that opens one day a week and has closed today.
        for (int day = 0; day <= 7; day++)
        {
            DateTime date = now.Date.AddDays(day);
            SiteOpeningHours? open = hours.FirstOrDefault(h => h.Weekday == date.DayOfWeek && date + h.ClosesAt > now);
            if (open is not null)
            {
                return (date + open.OpensAt, date + open.ClosesAt);
            }
        }

        return null;
    }
}
