using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.SupplierItemsControllerModels;

// An item as one supplier sells it. Price is what that supplier charges, before any discount.
public class SupplierItem : Item
{
    public decimal DiscountPercent { get; set; }
    public bool IsRetailPricePrinted { get; set; }
}