using System.Data;
using Dapper;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.ShoppingListModels;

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
        List<RequestedItem> requestdItems = dbConnection.Query<RequestedItem>(@"select i.itemId As Id, i.itemName As Name, quantity, stockRemaining, neededBy, retailPrice, valueOfMeasure, unitOfMeasure, i.itemType As type, i.itemCategory As category, brand
from ProcurementRequestItems As p
join Items as i on p.itemId = i.itemId
where p.procurementRequestId = @requestId
order by itemName;", new
        {
            requestId = requestId
        }).AsList();

        if (requestdItems.Count == 0)
        {
            return null;
        }

        // 2. Then Get All Matching Supplier Items for the Request
        List<SupplierOffer> supplierItems = dbConnection.Query<SupplierOffer>(@"select p.itemId As itemId, s.supplierName, price, discountPercent, isRetailPricePrinted, siteId, siteName
from ProcurementRequestItems As p
join ItemSuppliers as i on p.itemId = i.itemId
join Suppliers as s on s.supplierId = i.supplierId
join Sites as l on i.supplierId = l.supplierId
where procurementRequestId = @requestId;", new
        {
            requestId = requestId
        }).AsList();

        // 3. Get All the SiteIds for the RequestId & Use to Get All The Supplier Opening Times
        IEnumerable<OpeningHoursRow> openingHoursRows = dbConnection.Query<OpeningHoursRow>(@"select s.siteId, opensWeekday, opensAt, closesWeekday, closesAt
from ProcurementRequestItems As p
join ItemSuppliers as i on p.itemId = i.itemId
join Sites as s on i.supplierId = s.supplierId
join SiteOpeningHours as o on s.siteId = o.siteId
where procurementRequestId = @requestId;", new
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

