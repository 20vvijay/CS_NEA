using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.Models.SupplierItemsControllerModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistant.Controllers
{
    // Shows the page. Saving is done by the page posting to SupplierItemsApiController.
    [Authorize]
    public class SupplierItemsController : Controller
    {
        private readonly ISupplierService _supplierService;
        private readonly IItemService _itemService;

        public SupplierItemsController(ISupplierService supplierService, IItemService itemService)
        {
            _supplierService = supplierService;
            _itemService = itemService;
        }

        public IActionResult Index(int? supplierId)
        {
            if (!ModelState.IsValid)
            {
                return this.InvalidRequest();
            }

            SupplierItemsViewModel viewModel = new SupplierItemsViewModel { Suppliers = _supplierService.GetSuppliers() };

            if (supplierId is not null)
            {
                viewModel.SelectedSupplier = viewModel.Suppliers.FirstOrDefault(supplier => supplier.Id == supplierId);
                if (viewModel.SelectedSupplier is null)
                {
                    return NotFound();
                }

                viewModel.SupplierItems = _supplierService.GetItems(supplierId.Value);
                viewModel.AvailableItems = _itemService.GetItems();
            }

            return View(viewModel);
        }
    }
}
