using System.ComponentModel.DataAnnotations;

namespace ProcurementAssistant.Models;

// An item as one supplier sells it. Price is what that supplier charges, before any discount.
public class SupplierItem : Item
{
    public decimal DiscountPercent { get; set; }
    public bool IsRetailPricePrinted { get; set; }
}

// The JSON body of POST /api/suppliers/{supplierId}/items. Everything is nullable and required, so
// that a caller who leaves a value out is told, rather than having it saved as 0 or false.
public record SaveSupplierItemRequest
{
    [Required(ErrorMessage = "Select an item.")]
    public int? ItemId { get; set; }

    [Required(ErrorMessage = "Enter a price.")]
    [Range(0.01, 99999999.99, ErrorMessage = "Price must be between 0.01 and 99999999.99.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Enter a discount, or 0 for none.")]
    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
    public decimal? DiscountPercent { get; set; }

    [Required(ErrorMessage = "Say whether the retail price is printed on the label.")]
    public bool? IsRetailPricePrinted { get; set; }
}

public class SupplierItemsViewModel
{
    public IReadOnlyList<Supplier> Suppliers { get; set; } = [];

    // Null until a supplier is chosen.
    public Supplier? SelectedSupplier { get; set; }
    public IReadOnlyList<SupplierItem> SupplierItems { get; set; } = [];
    public IReadOnlyList<Item> AvailableItems { get; set; } = [];
}
