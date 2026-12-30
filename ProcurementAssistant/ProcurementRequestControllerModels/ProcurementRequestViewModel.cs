using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProcurementAssistant.CommonModels;

namespace ProcurementAssistant.ProcurementRequestControllerModels
{
    // Contains list of ItemViewModels being submitted & Available Items from the Database
    public class ProcurementRequestViewModel
    {
        // With no needed by date, an item can be bought on any day up to this many days from today.
        public const int DefaultDaysToBuy = 7;

        public List<RequestItemViewModel> Items { get; set; } = new();

        // What the dropdown offers. Filled in by the controller, never by the submitted form.
        [BindNever]
        [ValidateNever]
        public IReadOnlyList<Item> AvailableItems { get; set; } = [];
    }
}
