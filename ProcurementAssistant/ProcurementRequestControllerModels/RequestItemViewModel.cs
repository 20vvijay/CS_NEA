using System.ComponentModel.DataAnnotations;

namespace ProcurementAssistant.ProcurementRequestControllerModels;

// Procurement Request Per Item from the View
public record RequestItemViewModel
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