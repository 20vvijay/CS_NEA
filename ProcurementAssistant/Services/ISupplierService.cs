using System.Data;
using Dapper;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;
using ProcurementAssistant.Models.SupplierItemsControllerModels;

namespace ProcurementAssistant.Services;

public interface ISupplierService
{
    IReadOnlyList<Supplier> GetSuppliers();
    IReadOnlyList<SupplierItem> GetItems(int supplierId);
    bool SaveItem(int supplierId, SupplierItemEditRequest request);
}

public class SupplierService(IDbConnectionFactory dbConnectionFactory) : ISupplierService
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    public IReadOnlyList<Supplier> GetSuppliers()
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        return dbConnection.Query<Supplier>(
            "SELECT supplierId AS Id, supplierName AS Name FROM Suppliers ORDER BY supplierName").AsList();
    }

    public IReadOnlyList<SupplierItem> GetItems(int supplierId)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        return dbConnection.Query<SupplierItem>(
            """
            SELECT i.itemId AS Id, i.itemName AS Name, i.brand, i.valueOfMeasure, i.unitOfMeasure,
                   p.price, p.discountPercent, p.isRetailPricePrinted
            FROM ItemSuppliers p
                     JOIN Items i ON i.itemId = p.itemId
            WHERE p.supplierId = @SupplierId
            ORDER BY i.itemName, i.brand, i.valueOfMeasure
            """,
            new { SupplierId = supplierId }).AsList();
    }

    // Adds the item to the supplier, or updates it if the supplier already has it.
    // Returns false when there is no such supplier or item.
    public bool SaveItem(int supplierId, SupplierItemEditRequest request)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();

        bool bothExist = dbConnection.ExecuteScalar<bool>(
            """
            SELECT EXISTS (SELECT 1 FROM Suppliers WHERE supplierId = @SupplierId)
                   AND EXISTS (SELECT 1 FROM Items WHERE itemId = @ItemId)
            """,
            new { SupplierId = supplierId, request.ItemId });

        if (!bothExist)
        {
            return false;
        }

        dbConnection.Execute(
            """
            INSERT INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
            VALUES (@ItemId, @SupplierId, @Price, @DiscountPercent, @IsRetailPricePrinted)
            ON DUPLICATE KEY UPDATE price = @Price,
                                    discountPercent = @DiscountPercent,
                                    isRetailPricePrinted = @IsRetailPricePrinted
            """,
            new
            {
                SupplierId = supplierId,
                request.ItemId,
                request.Price,
                request.DiscountPercent,
                request.IsRetailPricePrinted
            });

        return true;
    }
}

public static partial class Extensions
{
    public static void AddSupplierService(this IServiceCollection services)
    {
        services.AddScoped<ISupplierService, SupplierService>();
    }
}
