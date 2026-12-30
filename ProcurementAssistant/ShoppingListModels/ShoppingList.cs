namespace ProcurementAssistant.ShoppingListModels;

// An item on a procurement request, as read back from the database.

// What one supplier site charges for one item.

// When a site can next be visited. Opens is in the past if it is open now.

public record ShoppingList(int RequestId, IReadOnlyList<ShoppingStop> Stops, IReadOnlyList<UnavailableItem> UnavailableItems)
{
    public decimal GoodsTotal => Stops.Sum(stop => stop.GoodsTotal);
    public decimal TravelTotal => Stops.Sum(stop => stop.TravelCost);
}