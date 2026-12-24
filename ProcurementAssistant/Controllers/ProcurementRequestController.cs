using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.Models;
using ProcurementAssistant.Services;

namespace ProcurementAssistant.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class ProcurementRequestController : Controller
    {
        // With no needed by date, an item can be bought on any day up to this many days from today.
        private const int DaysToBuyWhenNoDate = 7;

        private readonly IItemService _itemService;
        private readonly IProcurementRequestService _procurementRequestService;
        private readonly IShoppingListService _shoppingListService;
        private readonly TimeProvider _timeProvider;

        public ProcurementRequestController(
            IItemService itemService,
            IProcurementRequestService procurementRequestService,
            IShoppingListService shoppingListService,
            TimeProvider timeProvider)
        {
            _itemService = itemService;
            _procurementRequestService = procurementRequestService;
            _shoppingListService = shoppingListService;
            _timeProvider = timeProvider;
        }

        public IActionResult Index()
        {
            return View(new ProcurementRequestViewModel { AvailableItems = _itemService.GetItems() });
        }

        [HttpPost]
        public IActionResult Create(ProcurementRequestViewModel viewModel)
        {
            viewModel.AvailableItems = _itemService.GetItems();
            DateOnly today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
            AddRequestErrors(viewModel, today);

            if (!ModelState.IsValid)
            {
                // Show the form again with what was entered, so nothing has to be typed twice.
                return View("Index", viewModel);
            }

            foreach (ItemViewModel item in viewModel.Items)
            {
                item.NeededBy ??= today.AddDays(DaysToBuyWhenNoDate);
            }

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            int requestId = _procurementRequestService.Create(userId, viewModel.Items);

            return RedirectToAction(nameof(ShoppingList), new { id = requestId });
        }

        public IActionResult ShoppingList(int id)
        {
            if (!ModelState.IsValid)
            {
                return this.InvalidRequest();
            }

            ShoppingList? shoppingList = _shoppingListService.GetForRequest(id);
            return shoppingList is null ? NotFound() : View(shoppingList);
        }

        // The checks that attributes on the view model cannot make.
        private void AddRequestErrors(ProcurementRequestViewModel viewModel, DateOnly today)
        {
            if (viewModel.Items.Count == 0)
            {
                ModelState.AddModelError("", "At least one item must be added.");
            }

            if (viewModel.Items.DistinctBy(item => item.Id).Count() < viewModel.Items.Count)
            {
                ModelState.AddModelError("", "Each item can only be added once.");
            }

            if (viewModel.Items.Any(item => item.Id > 0 && viewModel.AvailableItems.All(available => available.Id != item.Id)))
            {
                ModelState.AddModelError("", "One of the items no longer exists.");
            }

            if (viewModel.Items.Any(item => item.NeededBy < today))
            {
                ModelState.AddModelError("", "The needed by date cannot be in the past.");
            }
        }
    }
}
