using ProcurementAssistant.Models;

namespace ProcurementAssistant.Models
{

    // An item on a procurement request, as read back from the database.
    public record ShoppingList(int RequestId, IReadOnlyList<ShoppingStop> Stops, IReadOnlyList<UnavailableItem> UnavailableItems)
    {
        public decimal GoodsTotal => Stops.Sum(stop => stop.GoodsTotal);
        public decimal TravelTotal => Stops.Sum(stop => stop.TravelCost);
    }

    public class ShoppingStop
    {
        public int GoodsTotal { get; set; }
        public int TravelCost { get; set; }
    }

    public class UnavailableItem(int ItemId)
    {
        public readonly int itemId = ItemId;
    }

    public class RequestedItem : Item
    {
        public int Quantity { get; set; }
        public int? StockRemaining { get; set; }
        public DateTime NeededBy { get; set; }
        public decimal? RetailPrice { get; set; }
    }

    public class SupplierItem : Item
    {
        public decimal DiscountPercent { get; set; }
        public bool IsRetailPricePrinted { get; set; }
    }

    public class SupplierOffer
    {
        public int percentageOffer { get; set; }

    } 

}
