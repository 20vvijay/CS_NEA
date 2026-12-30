namespace ProcurementAssistant.CommonModels;

// One period that a site is open for, every week. It can last past midnight or for several days, and a
// closing point earlier in the week than the opening one is in the following week.
public record OperationalTime
{
    public required WeekdayTime Opening { get; init; }
    public required WeekdayTime Closing { get; init; }

    // Closing at the point it opened means it never closes.
    public bool IsAlwaysOpen => Opening == Closing;
}
