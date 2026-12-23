namespace ProcurementAssistant.Models;

public class User
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? EmailAddress { get; set; }
    public int RoleId { get; set; }
}