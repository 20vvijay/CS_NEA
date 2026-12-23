using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using ProcurementAssistant.Models;

namespace ProcurementAssistant.Services;


public interface IUserService
{
    bool IsAuthenticatedUser(LoginViewModel model);
    User? GetByUsername(string username);
}

public class UserService(IDbConnectionFactory dbConnectionFactory) : IUserService
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    public bool IsAuthenticatedUser(LoginViewModel model)
    {  
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        PasswordHasher<LoginViewModel> hasher = new PasswordHasher<LoginViewModel>();

        // using means that dbconnection will be disposed of when the method exits, ensuring proper resource management.
        UserCredentials user = dbConnection.QuerySingle<UserCredentials>("SELECT username, passwordHash FROM Users WHERE Username = @Username", new { Username = model.Username });

        // Guard: core values must exist
        if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.PasswordHash))
        {
            return false;
        }

        return model.Username == user.Username && hasher.VerifyHashedPassword(model, user.PasswordHash, model.Password) != PasswordVerificationResult.Failed;
    }

    public User? GetByUsername(string username)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        return dbConnection.QuerySingleOrDefault<User>("SELECT userId, username, emailAddress, roleId FROM Users WHERE Username = @Username", new { Username = username });
    }

    public string HashPassword(LoginViewModel model)
    {
        PasswordHasher<LoginViewModel> hasher = new PasswordHasher<LoginViewModel>();

        string passwordHash = hasher.HashPassword(model, model.Password);

        return passwordHash;
    }

}

public class User
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? EmailAddress { get; set; }
    public int RoleId { get; set; }
}

public class UserCredentials
{
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
}

public static partial class Extensions
{
    public static void AddUserService(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
    }
}

