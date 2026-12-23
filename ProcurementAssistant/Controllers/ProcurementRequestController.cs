using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.Models;

namespace ProcurementAssistant.Controllers
{
    [Authorize]
    public class ProcurementRequestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create(ProcurementRequestViewModel viewModel)
        {
            if(viewModel.Items.Count == 0)
            {
                ModelState.AddModelError("", "At least one item must be added.");
                return RedirectToAction("Error", "Home");
            }

            return Redirect("~/ProcurementRequest/Index");
        }
    }
}
