using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FakeItEasy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Controllers;
using ProcurementAssistant.Models;
using ProcurementAssistant.ProcurementRequestControllerModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests.Controllers.Tests;

public class ProcurementRequestControllerShould
{
    private static readonly DateOnly Tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    private readonly IProcurementRequestPersister _requestPersister = A.Fake<IProcurementRequestPersister>();
    private readonly IShoppingListService _shoppingListService = A.Fake<IShoppingListService>();
    private readonly ProcurementRequestController _controller;

    public ProcurementRequestControllerShould()
    {
        IItemService itemService = A.Fake<IItemService>();
        A.CallTo(() => itemService.GetItems()).Returns([new Item { Id = 1 }, new Item { Id = 2 }]);

        ClaimsIdentity identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "7")]);
        _controller = new ProcurementRequestController(itemService, _requestPersister, _shoppingListService, TimeProvider.System)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            }
        };
    }

    [Fact]
    public void Saves_the_request_for_the_signed_in_user_and_shows_its_shopping_list()
    {
        // Arrange
        ProcurementRequestViewModel viewModel = RequestFor(Line(1, Tomorrow), Line(2, Tomorrow));
        A.CallTo(() => _requestPersister.SaveAndGetId(7, viewModel.Items)).Returns(42);

        // Act
        IActionResult result = _controller.Create(viewModel);

        // Assert
        RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("ShoppingList", redirect.ActionName);
        Assert.Equal(42, redirect.RouteValues!["id"]);
    }

    [Fact]
    public void Allows_a_week_only_for_items_with_no_needed_by_date()
    {
        // Arrange
        ProcurementRequestViewModel viewModel = RequestFor(Line(1, null), Line(2, Tomorrow));

        // Act
        _controller.Create(viewModel);

        // Assert
        DateOnly?[] expected = [Tomorrow.AddDays(6), Tomorrow];
        A.CallTo(() => _requestPersister.SaveAndGetId(7, A<IReadOnlyList<RequestItemViewModel>>.That.Matches(
            items => items.Select(item => item.NeededBy).SequenceEqual(expected)))).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public void Accepts_an_item_with_no_stock_or_needed_by_date()
    {
        // Arrange
        RequestItemViewModel requestItem = new RequestItemViewModel { Id = 1, Quantity = 1 };

        // Act
        bool isValid = Validator.TryValidateObject(requestItem, new ValidationContext(requestItem), null, validateAllProperties: true);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void Rejects_a_request_with_no_items()
    {
        AssertRejected(RequestFor(), "At least one item must be added.");
    }

    [Fact]
    public void Rejects_a_request_with_the_same_item_twice()
    {
        AssertRejected(RequestFor(Line(1, Tomorrow), Line(1, Tomorrow)), "Each item can only be added once.");
    }

    [Fact]
    public void Rejects_a_request_for_an_unknown_item()
    {
        AssertRejected(RequestFor(Line(99, Tomorrow)), "One of the items no longer exists.");
    }

    [Fact]
    public void Rejects_a_request_needed_in_the_past()
    {
        AssertRejected(RequestFor(Line(1, Tomorrow.AddDays(-3))), "The needed by date cannot be in the past.");
    }

    [Fact]
    public void Returns_not_found_when_the_request_does_not_exist()
    {
        // Arrange
        A.CallTo(() => _shoppingListService.GetForRequest(5)).Returns(null);

        // Act
        IActionResult result = _controller.ShoppingList(5);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    private void AssertRejected(ProcurementRequestViewModel viewModel, string expectedError)
    {
        // Act
        IActionResult result = _controller.Create(viewModel);

        // Assert
        Assert.Same(viewModel, Assert.IsType<ViewResult>(result).Model);
        Assert.Equal(expectedError, Assert.Single(_controller.ModelState[""]!.Errors).ErrorMessage);
        A.CallTo(_requestPersister).MustNotHaveHappened();
    }

    private static ProcurementRequestViewModel RequestFor(params RequestItemViewModel[] items) =>
        new ProcurementRequestViewModel { Items = [.. items] };

    private static RequestItemViewModel Line(int itemId, DateOnly? neededBy) =>
        new RequestItemViewModel { Id = itemId, Quantity = 1, StockRemaining = 0, NeededBy = neededBy };
}
