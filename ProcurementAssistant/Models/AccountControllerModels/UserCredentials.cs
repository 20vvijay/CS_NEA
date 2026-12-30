namespace ProcurementAssistant.Models.AccountControllerModels;

// The username and password hash from the database (for login verification)
public record UserCredentials
{
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
}