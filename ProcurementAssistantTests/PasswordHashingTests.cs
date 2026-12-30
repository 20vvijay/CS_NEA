using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using ProcurementAssistant.Models.AccountControllerModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests;

public class PasswordHashingTests
{
    [Fact]
    public void HashPassword()
    {
        // Arrange
        IDbConnectionFactory connectionFactory = A.Fake<IDbConnectionFactory>();
        UserService userService = new UserService(connectionFactory);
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
