namespace ProcurementAssistant.Models
{
    public record WeekdayTime
    {
        public DayOfWeek Weekday { get; set; }
        public DateTimeOffset Time { get; set; }
    }
}
