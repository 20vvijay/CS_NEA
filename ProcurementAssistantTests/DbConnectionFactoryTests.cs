using Microsoft.Extensions.Configuration;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests;

public class DbConnectionFactoryTests
{
    [Fact]
    public void CreateConnection_UsesConfiguredDefaultConnection()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=localhost;Database=procurement_test;User ID=test_user;Password=test_password"
            })
            .Build();
        IDbConnectionFactory factory = new DbConnectionFactory(configuration);

        using var connection = factory.CreateConnection();

        Assert.Equal("procurement_test", connection.Database);
    }

    [Fact]
    public void CreateConnection_ThrowsWhenConnectionStringIsMissing()
    {
        IConfiguration configuration = new ConfigurationBuilder().Build();
        IDbConnectionFactory factory = new DbConnectionFactory(configuration);

        Assert.Throws<InvalidOperationException>(() => factory.CreateConnection());
    }
}
