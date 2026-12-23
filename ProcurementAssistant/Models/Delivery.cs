namespace ProcurementAssistant.Models
{
    public class Delivery
    {
        public DateOnly Date { get; set; }
        public Supplier? Supplier { get; set; }
        public List<Item> Items { get; set; } = [];
        public decimal Total { get; set; }
        public decimal Tax { get; set; }
    }
}
