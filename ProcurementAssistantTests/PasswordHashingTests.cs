using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ProcurementAssistant.Models;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests;

public class PasswordHashingTests
{
    [Fact]
    public void HashPassword()
    {
        // Arrange

        IDbConnectionFactory testDbConnectionFactory = new TestDbConnectionFactory();
        UserService userService = new UserService(testDbConnectionFactory);
        LoginModel model = new LoginModel
        {
            Username = "testuser",
            Password = "password123"
        };
        PasswordHasher<LoginModel> hasher = new PasswordHasher<LoginModel>();

        // Act
        string passwordHash = userService.HashPassword(model);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(passwordHash));
        Assert.NotEqual(model.Password, passwordHash);
        Assert.Equal(
            PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(model, passwordHash, model.Password));
        Assert.Equal(
            PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(model, passwordHash, "incorrect-password"));
    }
}

public class TestDbConnectionFactory : IDbConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        throw new NotImplementedException();
    }
}
