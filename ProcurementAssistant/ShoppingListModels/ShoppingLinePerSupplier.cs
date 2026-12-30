namespace ProcurementAssistant.Models.ShoppingListModels;

public record ShoppingLinePerSupplier(RequestedItem Item, SupplierOffer Offer)
{
    public decimal Total => Offer.DiscountedPrice * Item.Quantity;

    // The share of the retail price that is profit. Null when there is no retail price to compare with.
    public decimal? ProfitMarginPercent =>
        Item.RetailPrice > 0 ? (Item.RetailPrice - Offer.DiscountedPrice) / Item.RetailPrice * 100 : null;
}