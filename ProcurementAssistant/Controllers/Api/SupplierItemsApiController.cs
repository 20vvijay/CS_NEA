using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.Models.SupplierItemsControllerModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistant.Controllers.Api
{
    // Used by the supplier items page, and written so that other apps can use it too. For now
    // [Authorize] means the login cookie; accepting bearer tokens is a separate task.
    // There is no antiforgery token because the body must be JSON, which a form on another
    // website cannot send, and because other apps would have no way to get one.
    [ApiController]
    [Authorize]
    [Route("api/suppliers/{supplierId:int}/items")]
    public class SupplierItemsApiController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SupplierItemsApiController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // Adds an item to a supplier, or updates it. [ApiController] has already returned 400 if
        // the request is not valid.
        [HttpPost]
        public IActionResult Save(int supplierId, SupplierItemEditRequest request)
        {
            if (!_supplierService.SaveItem(supplierId, request))
            {
                return Problem(title: "That supplier or item does not exist.", statusCode: StatusCodes.Status404NotFound);
            }

            return NoContent();
        }
    }
}
