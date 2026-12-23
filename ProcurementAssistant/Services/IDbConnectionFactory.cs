using System.Data;
using System.Security.Cryptography.X509Certificates;
using MySqlConnector;

namespace ProcurementAssistant.Services;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

public sealed class DbConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The 'ConnectionStrings:DefaultConnection' setting is missing or empty.");
        }

        return new MySqlConnection(connectionString);
    }
}

public static partial class Extensions
{
    public static void AddDbConnectionFactory(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
    }
}

// sealed to prevent inheritance and ensure that the factory is used as intended.