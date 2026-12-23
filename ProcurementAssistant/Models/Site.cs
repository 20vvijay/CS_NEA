namespace ProcurementAssistant.Models;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Address Address { get; set; }
    public OperationalTime OperationalTime { get; set; }
}