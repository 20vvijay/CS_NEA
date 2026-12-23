namespace ProcurementAssistant.Models;

public record OperationalTime
{
    public WeekdayTime? Opening { get; set; }
    public WeekdayTime? Closing { get; set; }
}