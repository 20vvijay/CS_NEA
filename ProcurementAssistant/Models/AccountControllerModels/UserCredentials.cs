namespace ProcurementAssistant.Models.AccountControllerModels;

public record UserCredentials
{
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
}