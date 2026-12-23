namespace ProcurementAssistant.Models
{
    public class Route
    {
        public Address? Start { get; set; }
        public List<Site> Stops { get; set; } = [];
        public Address? End { get; set; }
    }
}
