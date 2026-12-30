using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.Models.SupplierItemsControllerModels;

// An item as one supplier sells it. Price is what that supplier charges, before any discount.
public class SupplierItem : Item
{
    public decimal DiscountPercent { get; set; }
    public bool IsRetailPricePrinted { get; set; }
}

// The JSON body of POST /api/suppliers/{supplierId}/items. Everything is nullable and required, so
// that a caller who leaves a value out is told, rather than having it saved as 0 or false.