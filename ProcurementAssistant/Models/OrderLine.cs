namespace ProcurementAssistant.Models
{
    public record OrderLine
    {
        public Item? Item { get; set; }
        public int Quantity { get; set; }
    }
}
