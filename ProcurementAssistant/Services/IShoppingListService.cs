using System.Data;
using Dapper;
using ProcurementAssistant.Models;
using ProcurementAssistant.Models.ShoppingListModels;

namespace ProcurementAssistant.Services;

public interface IShoppingListService
{
    ShoppingList? GetForRequest(int requestId);
}

public class ShoppingListService(
    IDbConnectionFactory dbConnectionFactory,
    IConfiguration configuration,
    TimeProvider timeProvider) : IShoppingListService
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    // Null when there is no such request. Worked out afresh each time, so it always uses current prices.
    public ShoppingList? GetForRequest(int requestId)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();

        List<RequestedItem> items = dbConnection.Query<RequestedItem>(
            """
            SELECT i.itemId AS Id, i.itemName AS Name, i.brand, i.valueOfMeasure, i.unitOfMeasure, i.retailPrice,
                   r.quantity, r.stockRemaining, r.neededBy
            FROM ProcurementRequestItems r
                     JOIN Items i ON i.itemId = r.itemId
            WHERE r.procurementRequestId = @RequestId
            ORDER BY i.itemName
            """,
            new { RequestId = requestId }).AsList();

        if (items.Count == 0)
        {
            return null;
        }

        List<SupplierOffer> offers = dbConnection.Query<SupplierOffer>(
            """
            SELECT p.itemId, site.siteId, site.siteName, s.supplierName, site.distanceMiles,
                   p.price, p.discountPercent, p.isRetailPricePrinted
            FROM ProcurementRequestItems r
                     JOIN ItemSuppliers p ON p.itemId = r.itemId
                     JOIN Suppliers s ON s.supplierId = p.supplierId
                     JOIN Sites site ON site.supplierId = s.supplierId
            WHERE r.procurementRequestId = @RequestId
            """,
            new { RequestId = requestId }).AsList();

        ILookup<int, OperationalTime> openingHours = dbConnection.Query<OpeningHoursRow>(
            "SELECT siteId, opensWeekday, opensAt, closesWeekday, closesAt FROM SiteOpeningHours")
            .ToLookup(row => row.SiteId, row => row.ToOperationalTime());

        return ShoppingListPlanner.Plan(
            requestId,
            items,
            offers,
            openingHours,
            timeProvider.GetLocalNow().DateTime,
            configuration.GetSection("ShoppingList").Get<ShoppingListSettings>() ?? new ShoppingListSettings());
    }

    // A row of SiteOpeningHours. MySQL returns a TIME column as a TimeSpan.
    private class OpeningHoursRow
    {
        public int SiteId { get; set; }
        public DayOfWeek OpensWeekday { get; set; }
        public TimeSpan OpensAt { get; set; }
        public DayOfWeek ClosesWeekday { get; set; }
        public TimeSpan ClosesAt { get; set; }

        public OperationalTime ToOperationalTime() => new OperationalTime
        {
            Opening = new WeekdayTime(OpensWeekday, TimeOnly.FromTimeSpan(OpensAt)),
            Closing = new WeekdayTime(ClosesWeekday, TimeOnly.FromTimeSpan(ClosesAt))
        };
    }
}

public static partial class Extensions
{
    public static void AddShoppingListService(this IServiceCollection services)
    {
        services.AddScoped<IShoppingListService, ShoppingListService>();
    }
}
