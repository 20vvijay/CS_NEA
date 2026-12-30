using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using ProcurementAssistant.AccountControllerModels;

namespace ProcurementAssistant.Services;


public interface IUserService
{
    bool IsAuthenticatedUser(LoginModel model);
    User? GetByUsername(string username);
}

public class UserService : IUserService
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public UserService(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }


    public bool IsAuthenticatedUser(LoginModel model)
    {  
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        PasswordHasher<LoginModel> hasher = new PasswordHasher<LoginModel>();

        // using means that dbconnection will be disposed of when the method exits, ensuring proper resource management.

        UserCredentials? user = dbConnection.QuerySingleOrDefault<UserCredentials>("SELECT username, passwordHash FROM Users WHERE Username = @Username", new { Username = model.Username });

        // Guard: core values must exist
        if (string.IsNullOrEmpty(user?.Username) || string.IsNullOrEmpty(user?.PasswordHash))
        {
            return false;
        }

        return model.Username == user.Username && hasher.VerifyHashedPassword(model, user.PasswordHash, model.Password) != PasswordVerificationResult.Failed;
    }

    public User? GetByUsername(string username)
    {
        using IDbConnection dbConnection = _dbConnectionFactory.CreateConnection();
        return dbConnection.QuerySingleOrDefault<User>("SELECT id, username FROM Users WHERE Username = @Username", new { Username = username });
    }

    public string HashPassword(LoginModel model)
    {
        PasswordHasher<LoginModel> hasher = new PasswordHasher<LoginModel>();

        string passwordHash = hasher.HashPassword(model, model.Password);

        return passwordHash;
    }

}

public static partial class Extensions
{
    public static void AddUserService(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
    }
}

