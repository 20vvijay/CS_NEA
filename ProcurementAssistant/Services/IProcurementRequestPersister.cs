using System.Data;
using Dapper;
using ProcurementAssistant.ProcurementRequestControllerModels;

namespace ProcurementAssistant.Services;

public interface IProcurementRequestPersister
{
    int SaveAndGetId(int userId, IReadOnlyList<RequestItemViewModel> items);
}

public class ProcurementRequestPersister : IProcurementRequestPersister
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public ProcurementRequestPersister(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    // Saves the request and its items, and returns the new request's id.
    public int SaveAndGetId(int userId, IReadOnlyList<RequestItemViewModel> items)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();

        dbConnection.Open();

        // var request = dbConnection.Execute("INSERT INTO ProcurementRequests(requestedByUserId, createdUtc");

        using IDbTransaction dbTransaction = dbConnection.BeginTransaction();

        int requestId = dbConnection.ExecuteScalar<int>(@"insert into ProcurementRequests (requestedByUserId, createdUtc) 
                                                                                       values (@requestedByUserId, @createdUtc);
                                                              select LAST_INSERT_ID();",
            new
            {
                requestedByUserId = userId,
                createdUtc = DateTime.UtcNow
            }, dbTransaction);

        foreach (RequestItemViewModel item in items)
        {
            dbConnection.Execute(@"insert into ProcurementRequestItems (itemId, quantity, stockRemaining, neededBy, procurementRequestId)
                                                                values (@itemId, @quantity, @stockRemaining, @neededBy, @procurementRequestId);",
                new
                {
                    itemId = item.Id,
                    quantity = item.Quantity,
                    stockRemaining = item.StockRemaining,
                    neededBy = item.NeededBy,
                    procurementRequestId = requestId
                }, dbTransaction);
        }

        dbTransaction.Commit();
        return requestId;
    }
}

public static partial class Extensions
{
    public static void AddProcurementRequestService(this IServiceCollection services)
    {
        services.AddScoped<IProcurementRequestPersister, ProcurementRequestPersister>();
    }
}