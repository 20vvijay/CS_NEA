namespace ProcurementAssistant.ShoppingListModels;

public record SiteVisit(DateTime Opens, DateTime Closes, bool IsOpenNow, bool IsAlwaysOpen);