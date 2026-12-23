namespace ProcurementAssistant.Models
{
    public class Route
    {
        public int Id { get; set; }
        public Address? Start { get; set; }
        public List<Site> Stops { get; set; } = [];
        public Address? End { get; set; }
    }
}

// For now, depends on how Route Finding is implemented etc
