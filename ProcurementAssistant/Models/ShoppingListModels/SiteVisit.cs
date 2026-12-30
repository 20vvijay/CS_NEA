namespace ProcurementAssistant.Models.ShoppingListModels;

public record SiteVisit(DateTime Opens, DateTime Closes, bool IsOpenNow, bool IsAlwaysOpen);