using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.Models.ShoppingListModels;

public class RequestedItem : Item
{
    public int Quantity { get; set; }
    public int? StockRemaining { get; set; }
    public DateTime NeededBy { get; set; }
    public decimal? RetailPrice { get; set; }
}