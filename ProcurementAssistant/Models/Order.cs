namespace ProcurementAssistant.Models
{
    public class Order
    {
        public int Id { get; set; }
        public List<OrderLine> OrderLines { get; set; } = [];
        public DateOnly Date { get; set; }
        public decimal Total { get; set; }
        public decimal Tax { get; set; }
    }
}
