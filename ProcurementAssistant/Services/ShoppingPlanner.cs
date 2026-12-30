namespace ProcurementAssistant.Services;

using ProcurementAssistant.Models;

public class ShoppingPlanner
{
    public ShoppingList Plan()
    {

        List<RequestedItem> items = ;
        // int RequestId, IReadOnlyList<ShoppingStop> Stops, IReadOnlyList<UnavailableItem> UnavailableItems
        return null;
    }

    private List<SupplierOffer> GetUsableOffers(RequestedItem item, IReadOnlyList<SupplierOffer> offers,
        ILookup<int, OperationalTime> openingHours,
        DateTime now,
        ShoppingListSettings settings)
    {

        return null;
    }

    public List<Supplier> FindSuppliers(List<RequestedItem> requestedItems)
    {
        foreach (RequestedItem item in requestedItems)
        {

        }
        return new List<Supplier>();
    }
}




