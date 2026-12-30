using System.Data;
using System.Diagnostics.CodeAnalysis;
using Dapper;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;
using ProcurementAssistant.Models.ShoppingListModels;

namespace ProcurementAssistant.Services;

public interface IShoppingListService
{
    ShoppingList? GetForRequest(int requestId);
}

public class ShoppingListService : IShoppingListService
{
    private readonly IDbConnectionFactory _dbConnectionFactory;
    private readonly IConfiguration _configuration;
    private readonly TimeProvider _timeProvider;

    public ShoppingListService(IDbConnectionFactory dbConnectionFactory,
        IConfiguration configuration,
        TimeProvider timeProvider)
    {
        _configuration = configuration;
        _timeProvider = timeProvider;
        _dbConnectionFactory = dbConnectionFactory;
    }

    // Null when there is no such request. Worked out afresh each time, so it always uses current prices.
    public ShoppingList? GetForRequest(int requestId)
    {
        ShoppingListSettings shoppingListSettings = new ShoppingListSettings();
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();

        // 1. Get All ProcurementRequestItems for the RequestId
        IReadOnlyList<RequestedItem> requestdItems = dbConnection.Query<RequestedItem>(@"select itemId As Id, quantity, stockRemaining, neededBy
                                                                     from ProcurementRequestItems
                                                                     where procurementRequestId = @requestId;", new
        {
            requestId = requestId
        }).ToList();

        if (requestdItems.Count == 0)
        {
            return null;
        }

        // 2. Then Get All Matching Supplier Items for the Request
        IReadOnlyList<SupplierOffer> supplierItems = dbConnection.Query<SupplierOffer>(@"select p.itemId As itemId, supplierId, price, discountPercent, isRetailPricePrinted
                                                                                         from ProcurementRequestItems As p, ItemSuppliers As i
                                                                                         where p.itemId = i.itemId
                                                                                         and procurementRequestId = @requestId;", new
        {
            requestId = requestId
        }).ToList();

        // 3. Get All the SiteIds for the RequestId & Use to Get All The Supplier Opening Times
        IEnumerable<OpeningHoursRow> openingHoursRows = dbConnection.Query<OpeningHoursRow>(@"select s.siteId, opensWeekday, opensAt, closesWeekday, closesAt
                                                                                       from ProcurementRequestItems As p, ItemSuppliers As i, Sites as s, SiteOpeningHours as o
                                                                                       where p.itemId = i.itemId
                                                                                       and i.supplierId = s.supplierId
                                                                                       and s.siteId = o.siteId
                                                                                       and procurementRequestId = @requestId;", new
        {
            requestId = requestId
        });

        ILookup<int, OperationalTime> openingHours =
            openingHoursRows.ToLookup(row => row.SiteId, row => row.ToOperationalTime());

        // 4. Then pass these values into ShoppingPlan and return result
        return ShoppingListPlanner.Plan(requestId ,requestdItems, supplierItems, openingHours, DateTime.Now, shoppingListSettings);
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
