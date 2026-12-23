using System.Data;
using Dapper;
using ProcurementAssistant.Models;

namespace ProcurementAssistant.Services;

public interface IProcurementRequestService
{
    int Create(int userId, IReadOnlyList<ItemViewModel> items);
}

public class ProcurementRequestService(IDbConnectionFactory dbConnectionFactory) : IProcurementRequestService
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    // Saves the request and its items, and returns the new request's id.
    public int Create(int userId, IReadOnlyList<ItemViewModel> items)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        dbConnection.Open();

        // A transaction so a failure part way through cannot leave a request with items missing.
        using IDbTransaction transaction = dbConnection.BeginTransaction();

        int requestId = dbConnection.ExecuteScalar<int>(
            """
            INSERT INTO ProcurementRequests (requestedByUserId, createdUtc)
            VALUES (@UserId, UTC_TIMESTAMP());
            SELECT LAST_INSERT_ID();
            """,
            new { UserId = userId },
            transaction);

        dbConnection.Execute(
            """
            INSERT INTO ProcurementRequestItems (procurementRequestId, itemId, quantity, stockRemaining, neededBy)
            VALUES (@RequestId, @ItemId, @Quantity, @StockRemaining, @NeededBy)
            """,
            items.Select(item => new
            {
                RequestId = requestId,
                ItemId = item.Id,
                item.Quantity,
                StockRemaining = item.StockRemaining!.Value,
                NeededBy = item.NeededBy!.Value.ToDateTime(TimeOnly.MinValue)
            }),
            transaction);

        transaction.Commit();
        return requestId;
    }
}

public static partial class Extensions
{
    public static void AddProcurementRequestService(this IServiceCollection services)
    {
        services.AddScoped<IProcurementRequestService, ProcurementRequestService>();
    }
}
