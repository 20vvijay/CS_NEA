using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.SupplierCatalogueControllerModels;

// An item as one supplier sells it. Price is what that supplier charges, before any discount.
public class SupplierItem : Item
{
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }
    public bool IsRetailPricePrinted { get; set; }
}