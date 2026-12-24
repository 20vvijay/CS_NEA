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
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        decimal costPerMile)
    {
        // The next time each site is open. A site with no opening hours is left out.
        Dictionary<int, SiteVisit> visits = [];
        foreach (int siteId in offers.Select(offer => offer.SiteId).Distinct())
        {
            // pass the currentTime + the travel time to the site into NextOpening to see if it will be open when we get there
            if (NextOpening(openingHours[siteId], now) is { } visit)
            {
                visits[siteId] = visit;
            }
        }

        // The offers for each item from sites that open in time for it, best price first and then nearest.
        Dictionary<int, List<SupplierOffer>> usableOffers = items.ToDictionary(
            item => item.Id,
            item => PreferUnprintedPrices(offers
                .Where(offer => offer.ItemId == item.Id
                                && visits.TryGetValue(offer.SiteId, out SiteVisit? visit)
                                && AvailableDate(visit, now) <= item.NeededBy.Date)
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
                return new ShoppingStop(offer.SupplierName, offer.SiteName, offer.DistanceMiles,
                    TravelCost(offer, costPerMile), visits[site.Key], site.ToList());
            })
            .OrderBy(stop => AvailableDate(stop.Visit, now))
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

    // The first day the site can be visited, which is today if it is open now, even if it opened days ago.
    private static DateTime AvailableDate(SiteVisit visit, DateTime now) =>
        visit.IsOpenNow ? now.Date : visit.Opens.Date;

    // The period the site is open for now, or else the next one. Null when it has no opening hours.
    public static SiteVisit? NextOpening(IEnumerable<OperationalTime> openingHours, DateTime now) =>
        openingHours.Select(period => NextVisit(period, now)).MinBy(visit => visit.Opens);

    private static SiteVisit NextVisit(OperationalTime period, DateTime now)
    {
        // Start from the opening in the week before, as a long period could still be running from then.
        DateTime opens = now.Date.AddDays(period.Opening.Weekday - now.DayOfWeek - 7) + period.Opening.Time.ToTimeSpan();

        DateTime closes = opens.Date.AddDays(period.Closing.Weekday - period.Opening.Weekday) + period.Closing.Time.ToTimeSpan();
        if (closes <= opens)
        {
            closes = closes.AddDays(7);
        }

        while (closes <= now)
        {
            opens = opens.AddDays(7);
            closes = closes.AddDays(7);
        }

        return new SiteVisit(opens, closes, opens <= now, period.IsAlwaysOpen);
    }
}
