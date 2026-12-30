using System.Data;
using Dapper;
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
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();

        using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
        // 1. Get All ProcurementRequestItems for the RequestId
        IEnumerable<RequestedItem> requestdItems = dbConnection.Query<RequestedItem>(@"select itemId As Id, quantity, stockRemaining, neededBy
                                                                     from ProcurementRequestItems
                                                                     where procurementRequestId = @requestId;", new
        {
            requestId = requestId
        }, dbTransaction);

        // 2. Then Get All Matching Supplier Items for the Request
        IEnumerable<SupplierOffer> supplierItems = dbConnection.Query<SupplierOffer>(@"select supplerId, price, discountPercent, isRetailPricePrinted
                                                                                         from ProcurementRequestItems As p, ItemSuppliers As i
                                                                                         where p.itemId = i.itemId
                                                                                         and procurementRequestId = @requestId;", new
        {
            requestId = requestId
        }, dbTransaction);

        // 3. Get All the SiteIds for the RequestId


        // 4. Then Get All The Supplier Opening Times
        // 5. Then pass these values into ShoppingPlan and return result

        return null;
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
