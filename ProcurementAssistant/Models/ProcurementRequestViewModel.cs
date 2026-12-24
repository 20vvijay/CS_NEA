using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ProcurementAssistant.Models
{
    public class ProcurementRequestViewModel
    {
        // With no needed by date, an item can be bought on any day up to this many days from today.
        public const int DefaultDaysToBuy = 7;

        public List<ItemViewModel> Items { get; set; } = new();

        // What the dropdown offers. Filled in by the controller, never by the submitted form.
        [BindNever]
        [ValidateNever]
        public IReadOnlyList<Item> AvailableItems { get; set; } = [];
    }

    public record ItemViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Select an item in every row.")]
        public int Id { get; set; }

        [Range(1, 100000, ErrorMessage = "Quantity must be between 1 and 100000.")]
        public int Quantity { get; set; }

        // Optional. Null means it was not given, which is not the same as none in stock.
        [Range(0, 100000, ErrorMessage = "Stock must be between 0 and 100000.")]
        public int? StockRemaining { get; set; }

        // Optional. When it is left blank, the controller uses DefaultDaysToBuy.
        public DateOnly? NeededBy { get; set; }
    }
}
