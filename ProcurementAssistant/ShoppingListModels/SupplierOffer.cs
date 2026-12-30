namespace ProcurementAssistant.Models.ShoppingListModels;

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