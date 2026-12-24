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
        ShoppingListSettings settings)
    {
        // The offers for each item from sites that can be visited in time for it, best price first and then nearest.
        Dictionary<int, List<SupplierOffer>> usableOffers = items.ToDictionary(
            item => item.Id,
            item => PreferUnprintedPrices(offers
                .Where(offer => offer.ItemId == item.Id
                                && PlanStop([new ShoppingLine(item, offer)], openingHours, now, now, settings) is { } stop
                                && IsInTime(stop, item))
                .ToList())
                .OrderBy(offer => offer.DiscountedPrice)
                .ThenBy(offer => offer.DistanceMiles)
                .ToList());

        List<ShoppingStop> StopsFor(HashSet<int> sites) =>
            PlanStops(sites, items, usableOffers, openingHours, now, settings);

        List<ShoppingStop> stops = StopsFor(ChooseSites(items.Count, usableOffers, StopsFor));

        HashSet<int> boughtItems = stops.SelectMany(stop => stop.Lines).Select(line => line.Item.Id).ToHashSet();
        List<UnavailableItem> unavailable = items
            .Where(item => !boughtItems.Contains(item.Id))
            .Select(item => new UnavailableItem(item, offers.Any(offer => offer.ItemId == item.Id)
                ? "No supplier that sells this can be visited before it is needed."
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
        int itemCount,
        Dictionary<int, List<SupplierOffer>> usableOffers,
        Func<HashSet<int>, List<ShoppingStop>> stopsFor)
    {
        List<int> allSites = usableOffers.Values.SelectMany(offers => offers)
            .Select(offer => offer.SiteId).Distinct().Order().ToList();

        // Compared in order, so finding every item always matters more than saving money.
        (int MissingItems, decimal Cost) Score(HashSet<int> sites)
        {
            List<ShoppingStop> stops = stopsFor(sites);
            return (itemCount - stops.Sum(stop => stop.Lines.Count), stops.Sum(stop => stop.GoodsTotal + stop.TravelCost));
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

    /// <summary>
    /// Shares the items between the given sites and puts the trips in order. Picking more items
    /// takes longer, so a site may have time for some of its items but not all. Any that do not
    /// fit are moved to the next best of the sites, or left out if there is none.
    /// </summary>
    private static List<ShoppingStop> PlanStops(
        HashSet<int> sites,
        IReadOnlyList<RequestedItem> items,
        Dictionary<int, List<SupplierOffer>> usableOffers,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings)
    {
        Dictionary<int, List<SupplierOffer>> offersLeft = usableOffers.ToDictionary(
            item => item.Key,
            item => item.Value.Where(offer => sites.Contains(offer.SiteId)).ToList());

        while (true)
        {
            // Buys each item from the best offer it has left.
            List<ShoppingLine> lines = items
                .Where(item => offersLeft[item.Id].Count > 0)
                .Select(item => new ShoppingLine(item, offersLeft[item.Id][0]))
                .ToList();

            List<ShoppingStop> stops = OrderStops(lines, openingHours, now, settings, out ShoppingLine? doesNotFit);
            if (doesNotFit is null)
            {
                return stops;
            }

            offersLeft[doesNotFit.Item.Id].Remove(doesNotFit.Offer);
        }
    }

    /// <summary>
    /// Puts the trips in order, each one leaving after getting back from the one before. When
    /// there is a line that cannot be bought in time, stops there and returns it in doesNotFit.
    /// </summary>
    private static List<ShoppingStop> OrderStops(
        List<ShoppingLine> lines,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings,
        out ShoppingLine? doesNotFit)
    {
        List<ShoppingStop> stops = [];
        List<List<ShoppingLine>> sitesLeft = lines.GroupBy(line => line.Offer.SiteId).Select(site => site.ToList()).ToList();
        DateTime free = now;

        while (sitesLeft.Count > 0)
        {
            List<(List<ShoppingLine> Site, ShoppingStop Stop)> options = [];
            foreach (List<ShoppingLine> site in sitesLeft)
            {
                if (PlanStop(site, openingHours, free, now, settings) is not { } stop)
                {
                    doesNotFit = site[^1];
                    return stops;
                }

                options.Add((site, stop));
            }

            // Goes to the site with the least time to spare, unless another trip fits in before leaving for it.
            DateTime soonestBack = options.Min(option => option.Stop.Trip.BackAt);
            var next = options
                .Where(option => option.Stop.Trip.LeaveAt <= soonestBack)
                .OrderBy(option => option.Stop.Trip.LeaveBy)
                .ThenBy(option => option.Stop.DistanceMiles)
                .First();

            doesNotFit = next.Site.LastOrDefault(line => !IsInTime(next.Stop, line.Item));
            if (doesNotFit is not null)
            {
                return stops;
            }

            stops.Add(next.Stop);
            sitesLeft.Remove(next.Site);
            free = next.Stop.Trip.BackAt;
        }

        doesNotFit = null;
        return stops;
    }

    // Plans one trip to buy the lines, all from the same site, leaving no earlier than free.
    // Null when the site is never open for long enough.
    private static ShoppingStop? PlanStop(
        List<ShoppingLine> lines,
        ILookup<int, OperationalTime> openingHours,
        DateTime free,
        DateTime now,
        ShoppingListSettings settings)
    {
        SupplierOffer offer = lines[0].Offer;
        TimeSpan travelTime = settings.TravelTime(offer.DistanceMiles);
        TimeSpan shoppingTime = settings.ShoppingTime(lines.Count);

        // The site has to be open on arrival, and stay open until the shopping is finished.
        if (NextOpening(openingHours[offer.SiteId], free + travelTime, shoppingTime) is not { } visit)
        {
            return null;
        }

        DateTime arriveAt = Later(visit.Opens, free + travelTime);
        DateTime finishAt = arriveAt + shoppingTime;

        DateTime finishBy = lines.Min(line => EndOfDayNeeded(line.Item));
        if (!visit.IsAlwaysOpen && visit.Closes < finishBy)
        {
            finishBy = visit.Closes;
        }

        ShoppingTrip trip = new ShoppingTrip(
            LeaveAt: arriveAt - travelTime,
            LeaveBy: finishBy - shoppingTime - travelTime,
            ArriveAt: arriveAt,
            FinishAt: finishAt,
            BackAt: finishAt + travelTime);

        // It was open on arrival, but the page needs to know whether it is open now.
        return new ShoppingStop(offer.SupplierName, offer.SiteName, offer.DistanceMiles,
            TravelCost(offer, settings.CostPerMile), visit with { IsOpenNow = visit.Opens <= now }, trip, lines);
    }

    private static bool IsInTime(ShoppingStop stop, RequestedItem item) => stop.Trip.FinishAt <= EndOfDayNeeded(item);

    private static DateTime EndOfDayNeeded(RequestedItem item) => item.NeededBy.Date.AddDays(1);

    private static DateTime Later(DateTime first, DateTime second) => first > second ? first : second;

    // There and back.
    private static decimal TravelCost(SupplierOffer offer, decimal costPerMile) =>
        Math.Round(offer.DistanceMiles * 2 * costPerMile, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// The period the site is open for at the given time, or else the next one. Skips any that
    /// would end before the time needed there is up. Null when there is no such period.
    /// </summary>
    public static SiteVisit? NextOpening(
        IEnumerable<OperationalTime> openingHours, DateTime from, TimeSpan timeNeeded = default) =>
        openingHours
            .Select(period => NextVisit(period, from, timeNeeded))
            .OfType<SiteVisit>()
            .MinBy(visit => visit.Opens);

    private static SiteVisit? NextVisit(OperationalTime period, DateTime from, TimeSpan timeNeeded)
    {
        // Start from the opening in the week before, as a long period could still be running from then.
        DateTime opens = from.Date.AddDays(period.Opening.Weekday - from.DayOfWeek - 7) + period.Opening.Time.ToTimeSpan();

        DateTime closes = opens.Date.AddDays(period.Closing.Weekday - period.Opening.Weekday) + period.Closing.Time.ToTimeSpan();
        if (closes <= opens)
        {
            closes = closes.AddDays(7);
        }

        // A site that is always open does not really close, so there is always enough time.
        if (period.IsAlwaysOpen)
        {
            timeNeeded = TimeSpan.Zero;
        }

        if (closes - opens < timeNeeded)
        {
            return null;
        }

        while (closes <= from || Later(opens, from) + timeNeeded > closes)
        {
            opens = opens.AddDays(7);
            closes = closes.AddDays(7);
        }

        return new SiteVisit(opens, closes, opens <= from, period.IsAlwaysOpen);
    }
}
