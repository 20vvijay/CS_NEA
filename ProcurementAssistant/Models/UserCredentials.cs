namespace ProcurementAssistant.Models;

public record UserCredentials
{
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
}