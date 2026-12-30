using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;

namespace ProcurementAssistant.Controllers
{
    public static class ControllerExtensions
    {
        // For a page whose address has bad values in it, so there is no form to show again.
        // The error page lists the errors in ModelState.
        public static ViewResult InvalidRequest(this Controller controller)
        {
            controller.Response.StatusCode = StatusCodes.Status400BadRequest;
            return controller.ErrorPage(StatusCodes.Status400BadRequest);
        }

        public static ViewResult ErrorPage(this Controller controller, int statusCode) =>
            controller.View("Error", new ErrorViewModel
            {
                StatusCode = statusCode,
                RequestId = Activity.Current?.Id ?? controller.HttpContext.TraceIdentifier
            });
    }
}
