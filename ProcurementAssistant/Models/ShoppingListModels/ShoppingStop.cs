namespace ProcurementAssistant.Models.ShoppingListModels;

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