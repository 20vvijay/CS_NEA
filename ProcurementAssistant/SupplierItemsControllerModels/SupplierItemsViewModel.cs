using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.Models.SupplierItemsControllerModels;

public class SupplierItemsViewModel
{
    public IReadOnlyList<Supplier> Suppliers { get; set; } = [];

    // Null until a supplier is chosen.
    public Supplier? SelectedSupplier { get; set; }
    public IReadOnlyList<SupplierItem> SupplierItems { get; set; } = [];
    public IReadOnlyList<Item> AvailableItems { get; set; } = [];
}