using Microsoft.AspNetCore.Mvc;

namespace ProcurementAssistant.Controllers
{
    public class ProcurementRequestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
