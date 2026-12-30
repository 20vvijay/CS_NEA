namespace ProcurementAssistant.CommonModels;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Address Address { get; set; }
    public List<OperationalTime> OperationalTime { get; set; }
}