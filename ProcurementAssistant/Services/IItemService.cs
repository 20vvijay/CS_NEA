using System.Data;
using Dapper;
using ProcurementAssistant.Models;

namespace ProcurementAssistant.Services;

public interface IItemService
{
    IReadOnlyList<Item> GetItems();
}

public class ItemService(IDbConnectionFactory dbConnectionFactory) : IItemService
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    public IReadOnlyList<Item> GetItems()
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        return dbConnection.Query<Item>("SELECT itemId AS Id, itemName AS Name FROM Items ORDER BY itemName").AsList();
    }
}

public static partial class Extensions
{
    public static void AddItemService(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();
    }
}
