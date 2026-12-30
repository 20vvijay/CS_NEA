using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.Services;
using ProcurementAssistant.SupplierCatalogueControllerModels;

namespace ProcurementAssistant.Controllers
{
    // Shows the page. Saving is done by the page posting to SupplierItemsApiController.
    [Authorize]
    public class SupplierCatalogueController : Controller
    {
        private readonly ISupplierService _supplierService;
        private readonly IItemService _itemService;

        public SupplierCatalogueController(ISupplierService supplierService, IItemService itemService)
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

            SupplierCatalogueViewModel viewModel = new SupplierCatalogueViewModel { Suppliers = _supplierService.GetSuppliers() };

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
