namespace ProcurementAssistant.Models.ShoppingListModels;

// An item on a procurement request, as read back from the database.

// What one supplier site charges for one item.

// When a site can next be visited. Opens is in the past if it is open now.

public record ShoppingList(int RequestId, IReadOnlyList<ShoppingStop> Stops, IReadOnlyList<UnavailableItem> UnavailableItems)
{
    public decimal GoodsTotal => Stops.Sum(stop => stop.GoodsTotal);
    public decimal TravelTotal => Stops.Sum(stop => stop.TravelCost);
}

// The times for going to one site and back. LeaveAt is the earliest time worth leaving, and LeaveBy
// is the latest that still allows the shopping to be finished before the site closes and in time
// for every item bought there.

// One supplier site to visit.