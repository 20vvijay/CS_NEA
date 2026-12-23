namespace ProcurementAssistant.Models
{
    public class Site
    {
        public string? Name { get; set; }
        public Address? Address { get; set; }
        public List<OperationalTime> OpeningTimes { get; set; } = [];
    }
}
