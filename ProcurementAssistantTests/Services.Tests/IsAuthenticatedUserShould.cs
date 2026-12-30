using System.Data;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using ProcurementAssistant.Models.AccountControllerModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests.Services.Tests;

public class IsAuthenticatedUserShould
{
    private const string Username = "testuser";
    private const string Password = "password123";

    private readonly IDbConnectionFactory _connectionFactory = A.Fake<IDbConnectionFactory>();
    private readonly IDbConnection _connection = A.Fake<IDbConnection>();
    private readonly UserService _userService;

    public IsAuthenticatedUserShould()
    {
        A.CallTo(() => _connectionFactory.CreateConnection()).Returns(_connection);
        _userService = new UserService(_connectionFactory);
    }

    [Fact]
    public void Returns_true_when_username_and_password_match()
    {
        // Arrange
        DatabaseReturnsUser(Username, HashOf(Password));

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith(Username, Password));

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Returns_false_when_password_is_wrong()
    {
        // Arrange
        DatabaseReturnsUser(Username, HashOf(Password));

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith(Username, "incorrect-password"));

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Returns_false_when_there_is_no_such_user()
    {
        // Arrange
        DatabaseReturns(CredentialsTable());

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith(Username, Password));

        // Assert
        Assert.False(result);
    }

    // MySQL compares usernames without regard to case by default, so the query can find this user.
    [Fact]
    public void Returns_false_when_username_differs_only_by_case()
    {
        // Arrange
        DatabaseReturnsUser(Username, HashOf(Password));

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith("TestUser", Password));

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Returns_false_when_stored_password_hash_is_missing(string? passwordHash)
    {
        // Arrange
        DatabaseReturnsUser(Username, passwordHash);

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith(Username, Password));

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Returns_false_when_stored_username_is_missing(string? username)
    {
        // Arrange
        DatabaseReturnsUser(username, HashOf(Password));

        // Act
        bool result = _userService.IsAuthenticatedUser(LoginWith(Username, Password));

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Disposes_the_connection()
    {
        // Arrange
        DatabaseReturnsUser(Username, HashOf(Password));

        // Act
        _userService.IsAuthenticatedUser(LoginWith(Username, Password));

        // Assert
        A.CallTo(() => _connection.Dispose()).MustHaveHappenedOnceExactly();
    }

    private static LoginModel LoginWith(string username, string password) =>
        new LoginModel { Username = username, Password = password };

    private static string HashOf(string password) =>
        new PasswordHasher<LoginModel>().HashPassword(new LoginModel(), password);

    // Dapper runs the query through the connection's command, so fake the row that command reads.
    private void DatabaseReturnsUser(string? username, string? passwordHash)
    {
        DataTable table = CredentialsTable();
        table.Rows.Add(username, passwordHash);
        DatabaseReturns(table);
    }

    private static DataTable CredentialsTable()
    {
        DataTable table = new DataTable();
        table.Columns.Add("username", typeof(string));
        table.Columns.Add("passwordHash", typeof(string));
        return table;
    }

    private void DatabaseReturns(DataTable table)
    {
        IDbCommand command = A.Fake<IDbCommand>();
        A.CallTo(() => command.ExecuteReader(A<CommandBehavior>._)).Returns(table.CreateDataReader());
        A.CallTo(() => _connection.CreateCommand()).Returns(command);
    }
}
