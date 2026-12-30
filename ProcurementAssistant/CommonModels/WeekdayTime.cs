namespace ProcurementAssistant.CommonModels
{
    // A point in the week, in local time.
    public record WeekdayTime(DayOfWeek Weekday, TimeOnly Time);
}
