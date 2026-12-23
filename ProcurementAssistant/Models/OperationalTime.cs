namespace ProcurementAssistant.Models
{
    // One period a site is open for, e.g. Monday 08:00 to Monday 18:00.
    public class OperationalTime
    {
        public WeekdayTime? Opening { get; set; }
        public WeekdayTime? Closing { get; set; }
    }
}
