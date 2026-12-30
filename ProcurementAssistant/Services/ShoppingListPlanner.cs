using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;
using ProcurementAssistant.Models.ShoppingListModels;

namespace ProcurementAssistant.Services;

/// <summary>
///     Decides which supplier sites to visit and what to buy at each one, aiming for
///     the lowest total of goods (after discount) plus travel. The cheapest price for
///     an item also gives its best profit margin, so margin needs no rule of its own.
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
        var usableOffers = items.ToDictionary(
            item => item.Id,
            item => GetUsableOffersValue(item, offers, openingHours, now, settings));

        var stops = ShoppingStops(items, openingHours, now, settings, usableOffers);

        var boughtItems = stops.SelectMany(stop => stop.Lines).Select(line => line.Item.Id).ToHashSet();

        var unavailable = items
            .Where(item => !boughtItems.Contains(item.Id))
            .Select(item => new UnavailableItem(item, offers.Any(offer => offer.ItemId == item.Id)
                ? "No supplier that sells this can be visited before it is needed."
                : "No supplier has a price for this."))
            .ToList();

        return new ShoppingList(requestId, stops, unavailable);
    }

    /// <summary>
    ///     Starts with no sites, then keeps adding or removing whichever one site
    ///     improves the plan most, until nothing does. Trying every combination would
    ///     guarantee the best answer, but the number of them doubles with each site.
    /// </summary>
    private static List<ShoppingStop> ShoppingStops(
        IReadOnlyList<RequestedItem> items,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings,
        Dictionary<int, List<SupplierOffer>> usableOffers)
    {
        List<int> allSites = usableOffers.Values
            .SelectMany(offers => offers)
            .Select(offer => offer.SiteId)
            .Distinct()
            .OrderBy(siteId => siteId)
            .ToList();

        HashSet<int> chosenSites = new HashSet<int>();
        List<ShoppingStop> chosenStops = new List<ShoppingStop>();

        while (true)
        {
            HashSet<int> bestSites = chosenSites;
            List<ShoppingStop> bestStops = chosenStops;

            foreach (int siteId in allSites)
            {
                // The chosen sites with this one added, or taken away if it is already chosen.
                HashSet<int> sites = new HashSet<int>(chosenSites);
                if (!sites.Remove(siteId))
                {
                    sites.Add(siteId);
                }

                List<ShoppingStop> stops = PlanStops(sites, items, usableOffers, openingHours, now, settings);
                if (IsBetterPlan(stops, bestStops))
                {
                    bestSites = sites;
                    bestStops = stops;
                }
            }

            // Nothing was better than what was already chosen.
            if (bestSites == chosenSites)
            {
                return chosenStops;
            }

            chosenSites = bestSites;
            chosenStops = bestStops;
        }
    }

    // Finding more of the items always matters more than saving money.
    private static bool IsBetterPlan(List<ShoppingStop> stops, List<ShoppingStop> otherStops)
    {
        int itemCount = stops.Sum(stop => stop.Lines.Count);
        int otherItemCount = otherStops.Sum(stop => stop.Lines.Count);
        if (itemCount != otherItemCount)
        {
            return itemCount > otherItemCount;
        }

        return stops.Sum(stop => stop.GoodsTotal + stop.TravelCost)
               < otherStops.Sum(stop => stop.GoodsTotal + stop.TravelCost);
    }

    private static List<SupplierOffer> GetUsableOffersValue(RequestedItem item, IReadOnlyList<SupplierOffer> offers,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings)
    {
        var itemOffers = offers
            .Where(offer => IsValidOffer(item, openingHours, now, settings, offer))
            .ToList();

        var supplierOffers = PreferUnprintedPrices(itemOffers)
            .OrderBy(offer => offer.DiscountedPrice)
            .ThenBy(offer => offer.DistanceMiles)
            .ToList();

        return supplierOffers;
    }

    private static bool IsValidOffer(RequestedItem item, ILookup<int, OperationalTime> openingHours, DateTime now,
        ShoppingListSettings settings,
        SupplierOffer offer)
    {
        if (offer.ItemId != item.Id) return false;

        var planStop = PlanStop([new ShoppingLinePerSupplier(item, offer)], openingHours, now, now, settings);
        if (planStop == null) return false;

        return IsInTime(planStop, item);
    }

    /// <summary>
    ///     Where offers for an item cost the same, drops those with a retail price printed
    ///     on the label if there is one without. This comes before distance is considered.
    /// </summary>
    private static List<SupplierOffer> PreferUnprintedPrices(List<SupplierOffer> itemOffers)
    {
        return itemOffers
            .Where(offer => !offer.IsRetailPricePrinted
                            || !itemOffers.Any(other => !other.IsRetailPricePrinted
                                                        && other.DiscountedPrice == offer.DiscountedPrice))
            .ToList();
    }

    /// <summary>
    ///     Shares the items between the given sites and puts the trips in order. Picking more items
    ///     takes longer, so a site may have time for some of its items but not all. Any that do not
    ///     fit are moved to the next best of the sites, or left out if there is none.
    /// </summary>
    private static List<ShoppingStop> PlanStops(
        HashSet<int> sites,
        IReadOnlyList<RequestedItem> items,
        Dictionary<int, List<SupplierOffer>> usableOffers,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings)
    {
        var offersLeft = usableOffers.ToDictionary(
            item => item.Key,
            item => item.Value.Where(offer => sites.Contains(offer.SiteId)).ToList());

        while (true)
        {
            // Buys each item from the best offer it has left.
            var lines = items
                .Where(item => offersLeft[item.Id].Count > 0)
                .Select(item => new ShoppingLinePerSupplier(item, offersLeft[item.Id][0]))
                .ToList();

            var stops = OrderStops(lines, openingHours, now, settings, out var doesNotFit);
            if (doesNotFit is null) return stops;

            offersLeft[doesNotFit.Item.Id].Remove(doesNotFit.Offer);
        }
    }

    /// <summary>
    ///     Puts the trips in order, each one leaving after getting back from the one before. When
    ///     there is a line that cannot be bought in time, stops there and returns it in doesNotFit.
    /// </summary>
    private static List<ShoppingStop> OrderStops(
        List<ShoppingLinePerSupplier> lines,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings,
        out ShoppingLinePerSupplier? doesNotFit)
    {
        List<ShoppingStop> stops = [];
        var sitesLeft = lines.GroupBy(line => line.Offer.SiteId).Select(site => site.ToList()).ToList();
        var free = now;

        while (sitesLeft.Count > 0)
        {
            List<(List<ShoppingLinePerSupplier> Site, ShoppingStop Stop)> options = [];
            foreach (var site in sitesLeft)
            {
                if (PlanStop(site, openingHours, free, now, settings) is not { } stop)
                {
                    doesNotFit = site[^1];
                    return stops;
                }

                options.Add((site, stop));
            }

            // Goes to the site with the least time to spare, unless another trip fits in before leaving for it.
            var soonestBack = options.Min(option => option.Stop.Trip.BackAt);
            var next = options
                .Where(option => option.Stop.Trip.LeaveAt <= soonestBack)
                .OrderBy(option => option.Stop.Trip.LeaveBy)
                .ThenBy(option => option.Stop.DistanceMiles)
                .First();

            doesNotFit = next.Site.LastOrDefault(line => !IsInTime(next.Stop, line.Item));
            if (doesNotFit is not null) return stops;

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
        List<ShoppingLinePerSupplier> lines,
        ILookup<int, OperationalTime> openingHours,
        DateTime free,
        DateTime now,
        ShoppingListSettings settings)
    {
        var offer = lines[0].Offer;
        var travelTime = settings.TravelTime(offer.DistanceMiles);
        var shoppingTime = settings.ShoppingTime(lines.Count);

        // The site has to be open on arrival, and stay open until the shopping is finished.
        if (NextOpening(openingHours[offer.SiteId], free + travelTime, shoppingTime) is not { } visit) return null;

        var arriveAt = Later(visit.Opens, free + travelTime);
        var finishAt = arriveAt + shoppingTime;

        var finishBy = lines.Min(line => EndOfDayNeeded(line.Item));
        if (!visit.IsAlwaysOpen && visit.Closes < finishBy) finishBy = visit.Closes;

        var trip = new ShoppingTrip(
            arriveAt - travelTime,
            finishBy - shoppingTime - travelTime,
            arriveAt,
            finishAt,
            finishAt + travelTime);

        // It was open on arrival, but the page needs to know whether it is open now.
        return new ShoppingStop(offer.SupplierName, offer.SiteName, offer.DistanceMiles,
            TravelCost(offer, settings.CostPerMile), visit with { IsOpenNow = visit.Opens <= now }, trip, lines);
    }

    private static bool IsInTime(ShoppingStop stop, RequestedItem item)
    {
        return EndOfDayNeeded(item) >= stop.Trip.FinishAt;
    }

    private static DateTime EndOfDayNeeded(RequestedItem item)
    {
        return item.NeededBy.Date.AddDays(1);
    }

    private static DateTime Later(DateTime first, DateTime second)
    {
        return first > second ? first : second;
    }

    // There and back.
    private static decimal TravelCost(SupplierOffer offer, decimal costPerMile)
    {
        return Math.Round(offer.DistanceMiles * 2 * costPerMile, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    ///     The period the site is open for at the given time, or else the next one. Skips any that
    ///     would end before the time needed there is up. Null when there is no such period.
    /// </summary>
    public static SiteVisit? NextOpening(
        IEnumerable<OperationalTime> openingHours, DateTime from, TimeSpan timeNeeded = default)
    {
        return openingHours
            .Select(period => NextVisit(period, from, timeNeeded))
            .OfType<SiteVisit>()
            .MinBy(visit => visit.Opens);
    }

    private static SiteVisit? NextVisit(OperationalTime period, DateTime from, TimeSpan timeNeeded)
    {
        // Start from the opening in the week before, as a long period could still be running from then.
        var opens = from.Date.AddDays(period.Opening.Weekday - from.DayOfWeek - 7) + period.Opening.Time.ToTimeSpan();

        var closes = opens.Date.AddDays(period.Closing.Weekday - period.Opening.Weekday) +
                     period.Closing.Time.ToTimeSpan();
        if (closes <= opens) closes = closes.AddDays(7);

        // A site that is always open does not really close, so there is always enough time.
        if (period.IsAlwaysOpen) timeNeeded = TimeSpan.Zero;

        if (closes - opens < timeNeeded) return null;

        while (closes <= from || Later(opens, from) + timeNeeded > closes)
        {
            opens = opens.AddDays(7);
            closes = closes.AddDays(7);
        }

        return new SiteVisit(opens, closes, opens <= from, period.IsAlwaysOpen);
    }
}