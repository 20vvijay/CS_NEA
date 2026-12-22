namespace ProcurementAssistant.Services;

public interface IUserService
{
    bool IsAuthenticatedUser(string username, string password);
    User? GetByUsername(string username);
}

public class UserService : IUserService
{
    public bool IsAuthenticatedUser(string username, string password)
    {
        if (username == "admin" && password == "password")
        {
            return true;
        }

        return false;
    }

    public User? GetByUsername(string username)
    {
        if (username == "admin")
        {
            return new User(1)
            {
                UserName = "admin",
                EmailAddress = "admin@example.com",
                PasswordHash = "hashed_password",
                RoleId = 1
            };
        }

        return null;
    }

}

public class User(int id)
{
    public int UserId => id;
    public string? UserName { get; set; }
    public string? EmailAddress { get; set; }
    public string? PasswordHash { get; set; }
    public int RoleId { get; set; }
}

public static class Extensions
{
    public static void AddUserService(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
    }
}