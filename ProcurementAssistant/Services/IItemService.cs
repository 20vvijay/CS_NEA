using System.Data;
using Dapper;
using ProcurementAssistant.CommonModels;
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
        // The last Name column is the category's, so splitOn starts the ItemCategory there.

        return dbConnection.Query<Item, ItemCategory, Item>(
            """
            SELECT itemId AS Id, itemName AS Name, brand, valueOfMeasure, unitOfMeasure, itemCategory AS Name
            FROM Items
            ORDER BY itemCategory, itemName, brand, valueOfMeasure
            """,
            (item, category) =>
            {
                item.Category = category;
                return item;
            },
            splitOn: "Name").AsList();
    }
}

public static partial class Extensions
{
    public static void AddItemService(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();
    }
}
