namespace ProcurementAssistant.Models.ShoppingListModels;

// The averages used to plan shopping trips. Set in the ShoppingList section of appsettings.json.
public record ShoppingListSettings
{
    public decimal CostPerMile { get; init; } = 0.45m;
    public double AverageSpeedMph { get; init; } = 30;

    // Parking, getting a trolley and going into the store. Counted once for each store.
    public double PreparationMinutes { get; init; } = 15;

    // Counted once for each different item, however many of it are bought.
    public double PickingMinutesPerItem { get; init; } = 5;

    // One way, rounded up to a whole minute.
    public TimeSpan TravelTime(decimal miles) =>
        TimeSpan.FromMinutes(Math.Ceiling((double)miles / AverageSpeedMph * 60));

    public TimeSpan ShoppingTime(int itemCount) =>
        TimeSpan.FromMinutes(PreparationMinutes + PickingMinutesPerItem * itemCount);
}
