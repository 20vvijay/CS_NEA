namespace ProcurementAssistant.Models;

// An item on a procurement request, as read back from the database.
public class RequestedItem : Item
{
    public int Quantity { get; set; }
    public int? StockRemaining { get; set; }
    public DateTime NeededBy { get; set; }
    public decimal? RetailPrice { get; set; }
}

// What one supplier site charges for one item.
public class SupplierOffer
{
    public int ItemId { get; set; }
    public int SiteId { get; set; }
    public string SiteName { get; set; } = "";
    public string SupplierName { get; set; } = "";
    public decimal DistanceMiles { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }
    public bool IsRetailPricePrinted { get; set; }

    public decimal DiscountedPrice => Math.Round(Price * (1 - DiscountPercent / 100), 2, MidpointRounding.AwayFromZero);
}

// When a site can next be visited. Opens is in the past if it is open now.
public record SiteVisit(DateTime Opens, DateTime Closes, bool IsOpenNow, bool IsAlwaysOpen);

public record ShoppingList(int RequestId, IReadOnlyList<ShoppingStop> Stops, IReadOnlyList<UnavailableItem> UnavailableItems)
{
    public decimal GoodsTotal => Stops.Sum(stop => stop.GoodsTotal);
    public decimal TravelTotal => Stops.Sum(stop => stop.TravelCost);
}

// The times for going to one site and back. LeaveAt is the earliest time worth leaving, and LeaveBy
// is the latest that still allows the shopping to be finished before the site closes and in time
// for every item bought there.
public record ShoppingTrip(DateTime LeaveAt, DateTime LeaveBy, DateTime ArriveAt, DateTime FinishAt, DateTime BackAt);

// One supplier site to visit.
public record ShoppingStop(
    string SupplierName,
    string SiteName,
    decimal DistanceMiles,
    decimal TravelCost,
    SiteVisit Visit,
    ShoppingTrip Trip,
    IReadOnlyList<ShoppingLinePerSupplier> Lines)
{
    public decimal GoodsTotal => Lines.Sum(line => line.Total);
}

public record ShoppingLinePerSupplier(RequestedItem Item, SupplierOffer Offer)
{
    public decimal Total => Offer.DiscountedPrice * Item.Quantity;

    // The share of the retail price that is profit. Null when there is no retail price to compare with.
    public decimal? ProfitMarginPercent =>
        Item.RetailPrice > 0 ? (Item.RetailPrice - Offer.DiscountedPrice) / Item.RetailPrice * 100 : null;
}

public record UnavailableItem(RequestedItem Item, string Reason);
