namespace ProcurementAssistant.Models
{
    public class ProcurementRequestViewModel
    {
        public List<ItemViewModel> Items { get; set; } = new();
    }

    public record ItemViewModel
    {
        public int Id { get; set; }

        public int Quantity { get; set; }
    }
}
