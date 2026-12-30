using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.SupplierItemsControllerModels;

public class SupplierCatalogueViewModel
{
    public IReadOnlyList<Supplier> Suppliers { get; set; } = [];

    // Null until a supplier is chosen.
    public Supplier? SelectedSupplier { get; set; }
    public IReadOnlyList<SupplierItem> SupplierItems { get; set; } = [];
    public IReadOnlyList<Item> AvailableItems { get; set; } = [];
}