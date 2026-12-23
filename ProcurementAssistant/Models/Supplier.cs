namespace ProcurementAssistant.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public string WebURL { get; set; }
        public IReadOnlyCollection<Site> Sites { get; }

    }
}
