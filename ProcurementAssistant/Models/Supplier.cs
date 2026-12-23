namespace ProcurementAssistant.Models
{
    public class Supplier
    {
        public string? Name { get; set; }
        public Uri? WebUrl { get; set; }
        public List<Site> Sites { get; set; } = [];
    }
}
