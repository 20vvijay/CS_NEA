namespace ProcurementAssistant.Models.AccountControllerModels;

// Get user information for use in the cookie
public class User
{
    public int Id { get; set; }
    public string? UserName { get; set; }
    public string? EmailAddress { get; set; }
    public int RoleId { get; set; }
}