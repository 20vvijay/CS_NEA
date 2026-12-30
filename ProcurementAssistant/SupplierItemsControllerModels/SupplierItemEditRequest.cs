using System.ComponentModel.DataAnnotations;

namespace ProcurementAssistant.Models.SupplierItemsControllerModels;

public record SupplierItemEditRequest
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