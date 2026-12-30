using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;
using ProcurementAssistant.Models.ShoppingListModels;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests.Services.Tests;

public class ShoppingListPlannerShould
{
    private const int Apples = 1;
    private const int Rice = 2;
    private const int Near = 10;
    private const int Far = 20;

    // A Wednesday.
    private static readonly DateTime Now = new DateTime(2026, 12, 23, 12, 0, 0);

    // At 60 mph each mile takes a minute.
    private static readonly ShoppingListSettings Settings = new ShoppingListSettings
    {
        CostPerMile = 0.45m, AverageSpeedMph = 60, PreparationMinutes = 15, PickingMinutesPerItem = 5
    };

    [Fact]
    public void Buys_from_the_cheapest_site_when_distances_are_equal()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 2.00m, miles: 1), Offer(Apples, Far, 1.50m, miles: 1)];

        // Act
        ShoppingList list = Plan([Request(Apples)], offers);

        // Assert
        Assert.Equal(Far, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Compares_prices_after_discount()
    {
        // Arrange
        SupplierOffer[] offers =
            [Offer(Apples, Near, 2.00m, miles: 1), Offer(Apples, Far, 2.20m, miles: 1, discountPercent: 50)];

        // Act
        ShoppingList list = Plan([Request(Apples)], offers);

        // Assert
        ShoppingLinePerSupplier linePerSupplier = Assert.Single(Assert.Single(list.Stops).Lines);
        Assert.Equal(Far, linePerSupplier.Offer.SiteId);
        Assert.Equal(1.10m, linePerSupplier.Total);
    }

    [Fact]
    public void Prefers_an_unprinted_retail_price_when_prices_are_the_same()
    {
        // Arrange
        SupplierOffer printed = Offer(Apples, Near, 2.00m, miles: 1);
        printed.IsRetailPricePrinted = true;

        // Act
        ShoppingList list = Plan([Request(Apples)], [printed, Offer(Apples, Far, 2.00m, miles: 5)]);

        // Assert
        Assert.Equal(Far, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Buys_with_a_printed_retail_price_when_it_is_cheaper()
    {
        // Arrange
        SupplierOffer printed = Offer(Apples, Near, 1.90m, miles: 1);
        printed.IsRetailPricePrinted = true;

        // Act
        ShoppingList list = Plan([Request(Apples)], [printed, Offer(Apples, Far, 2.00m, miles: 1)]);

        // Assert
        Assert.Equal(Near, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Avoids_a_cheaper_site_when_travel_costs_more_than_it_saves()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 2.00m, miles: 1), Offer(Apples, Far, 1.50m, miles: 20)];

        // Act
        ShoppingList list = Plan([Request(Apples)], offers);

        // Assert
        Assert.Equal(Near, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Travels_further_when_the_quantity_makes_it_worthwhile()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 2.00m, miles: 1), Offer(Apples, Far, 1.50m, miles: 20)];

        // Act
        ShoppingList list = Plan([Request(Apples, quantity: 100)], offers);

        // Assert
        Assert.Equal(Far, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Buys_everything_at_one_site_when_that_is_cheaper_than_two_trips()
    {
        // Arrange
        const int oneStop = 30;
        SupplierOffer[] offers =
        [
            Offer(Apples, Near, 1.00m, miles: 10), Offer(Rice, Far, 1.00m, miles: 10),
            Offer(Apples, oneStop, 2.00m, miles: 10), Offer(Rice, oneStop, 2.00m, miles: 10)
        ];

        // Act
        ShoppingList list = Plan([Request(Apples), Request(Rice)], offers);

        // Assert
        ShoppingStop stop = Assert.Single(list.Stops);
        Assert.All(stop.Lines, line => Assert.Equal(oneStop, line.Offer.SiteId));
        Assert.Equal(2, stop.Lines.Count);
        Assert.Equal(9.00m, stop.TravelCost);
    }

    [Fact]
    public void Visits_two_sites_when_neither_sells_everything()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 1.00m, miles: 1), Offer(Rice, Far, 1.00m, miles: 50)];

        // Act
        ShoppingList list = Plan([Request(Apples), Request(Rice)], offers);

        // Assert
        Assert.Equal(2, list.Stops.Count);
        Assert.Empty(list.UnavailableItems);
    }

    [Fact]
    public void Avoids_a_cheaper_site_that_opens_after_the_item_is_needed()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 2.00m, miles: 1), Offer(Apples, Far, 1.00m, miles: 1)];
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Wednesday), Open(Far, DayOfWeek.Friday)];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 1)], offers, hours);

        // Assert
        Assert.Equal(Near, Assert.Single(Assert.Single(list.Stops).Lines).Offer.SiteId);
    }

    [Fact]
    public void Visits_next_week_when_the_site_has_already_closed_on_its_only_day()
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Wednesday, closesAt: 12)];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 7)], [Offer(Apples, Near, 1m, miles: 1)], hours);

        // Assert
        Assert.Equal(new DateTime(2026, 12, 30, 8, 0, 0), Assert.Single(list.Stops).Visit.Opens);
    }

    [Fact]
    public void Reports_an_item_that_nobody_sells()
    {
        // Act
        ShoppingList list = Plan([Request(Apples)], []);

        // Assert
        Assert.Empty(list.Stops);
        Assert.Equal("No supplier has a price for this.", Assert.Single(list.UnavailableItems).Reason);
    }

    [Fact]
    public void Reports_an_item_when_no_site_opens_in_time()
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Friday)];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 1)], [Offer(Apples, Near, 1m, miles: 1)], hours);

        // Assert
        Assert.Empty(list.Stops);
        Assert.Equal("No supplier that sells this can be visited before it is needed.", Assert.Single(list.UnavailableItems).Reason);
    }

    [Fact]
    public void Counts_a_site_that_opened_yesterday_and_is_still_open_as_available_today()
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours =
            [(Far, Period(DayOfWeek.Tuesday, 10, DayOfWeek.Thursday, 23)), Open(Near, DayOfWeek.Wednesday)];
        SupplierOffer[] offers = [Offer(Rice, Far, 1.00m, miles: 9), Offer(Apples, Near, 1.00m, miles: 1)];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 0), Request(Rice, neededInDays: 0)], offers, hours);

        // Assert: both are open today, so the nearer one comes first.
        Assert.Equal([1m, 9m], list.Stops.Select(stop => stop.DistanceMiles));
    }

    // December 2026: Sunday is the 20th and 27th.
    [Theory]
    [InlineData("2026-12-20 09:00", "2026-12-20 10:00", "2026-12-21 23:00", false)] // Before it opens
    [InlineData("2026-12-20 10:00", "2026-12-20 10:00", "2026-12-21 23:00", true)]  // As it opens
    [InlineData("2026-12-21 09:00", "2026-12-20 10:00", "2026-12-21 23:00", true)]  // The day after
    [InlineData("2026-12-21 23:00", "2026-12-27 10:00", "2026-12-28 23:00", false)] // As it closes
    public void Finds_the_opening_of_a_site_open_from_sunday_morning_to_monday_night(
        string now, string opens, string closes, bool isOpenNow)
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening(
            [Period(DayOfWeek.Sunday, 10, DayOfWeek.Monday, 23)], DateTime.Parse(now));

        // Assert
        Assert.Equal(new SiteVisit(DateTime.Parse(opens), DateTime.Parse(closes), isOpenNow, IsAlwaysOpen: false), visit);
    }

    [Theory]
    [InlineData("2026-12-19 21:00", true)]  // Saturday night
    [InlineData("2026-12-20 01:00", true)]  // Sunday morning, in a new week for DayOfWeek
    [InlineData("2026-12-19 12:00", false)]
    public void Finds_the_opening_of_a_site_open_from_saturday_night_to_sunday_morning(string now, bool isOpenNow)
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening(
            [Period(DayOfWeek.Saturday, 20, DayOfWeek.Sunday, 2)], DateTime.Parse(now));

        // Assert
        Assert.Equal(
            new SiteVisit(new DateTime(2026, 12, 19, 20, 0, 0), new DateTime(2026, 12, 20, 2, 0, 0), isOpenNow, IsAlwaysOpen: false),
            visit);
    }

    [Fact]
    public void Finds_a_period_that_opened_on_the_same_weekday_last_week()
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening([Period(DayOfWeek.Wednesday, 18, DayOfWeek.Wednesday, 13)], Now);

        // Assert
        Assert.Equal(Now.Date.AddDays(-7).AddHours(18), visit!.Opens);
        Assert.True(visit.IsOpenNow);
    }

    [Fact]
    public void Finds_the_second_opening_of_the_day_when_the_first_has_ended()
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening(
            [Period(DayOfWeek.Wednesday, 8, DayOfWeek.Wednesday, 12), Period(DayOfWeek.Wednesday, 14, DayOfWeek.Wednesday, 18)], Now);

        // Assert
        Assert.Equal(Now.Date.AddHours(14), visit!.Opens);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(6)]
    public void Is_open_every_day_when_a_site_opens_and_closes_at_the_same_point(int days)
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening(
            [Period(DayOfWeek.Monday, 0, DayOfWeek.Monday, 0)], Now.AddDays(days));

        // Assert
        Assert.True(visit!.IsOpenNow);
        Assert.True(visit.IsAlwaysOpen);
    }

    [Fact]
    public void Finds_no_opening_when_a_site_has_no_opening_hours()
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening([], Now);

        // Assert
        Assert.Null(visit);
    }

    [Fact]
    public void Allows_for_travel_preparation_and_picking_each_item()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 1.00m, miles: 30), Offer(Rice, Near, 1.00m, miles: 30)];

        // Act
        ShoppingList list = Plan([Request(Apples, quantity: 9), Request(Rice)], offers);

        // Assert: 30 minutes each way, and 15 + 2 x 5 minutes in the store, which closes at 18:00.
        Assert.Equal(
            new ShoppingTrip(LeaveAt: Now, LeaveBy: At(17, 5), ArriveAt: At(12, 30), FinishAt: At(12, 55), BackAt: At(13, 25)),
            Assert.Single(list.Stops).Trip);
    }

    [Fact]
    public void Leaves_in_time_to_arrive_when_the_site_opens()
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Thursday)];

        // Act
        ShoppingList list = Plan([Request(Apples)], [Offer(Apples, Near, 1.00m, miles: 30)], hours);

        // Assert
        Assert.Equal(At(7, 30).AddDays(1), Assert.Single(list.Stops).Trip.LeaveAt);
    }

    [Theory]
    [InlineData(40, 23)] // Arrives at 12:40 with exactly the 20 minutes needed
    [InlineData(41, 30)] // Arrives a minute too late, so goes the next week
    public void Goes_only_if_there_is_time_to_finish_before_the_site_closes(int miles, int expectedDay)
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Wednesday, closesAt: 13)];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 7)], [Offer(Apples, Near, 1.00m, miles)], hours);

        // Assert
        Assert.Equal(expectedDay, Assert.Single(list.Stops).Trip.ArriveAt.Day);
    }

    [Fact]
    public void Leaves_out_only_the_items_there_is_no_time_to_pick()
    {
        // Arrange: arrives at 12:37, which leaves 23 minutes.
        (int SiteId, OperationalTime Period)[] hours = [Open(Near, DayOfWeek.Wednesday, closesAt: 13)];
        SupplierOffer[] offers = [Offer(Apples, Near, 1.00m, miles: 37), Offer(Rice, Near, 1.00m, miles: 37)];

        // Act
        ShoppingList list = Plan([Request(Apples), Request(Rice)], offers, hours);

        // Assert
        Assert.Equal(Apples, Assert.Single(Assert.Single(list.Stops).Lines).Item.Id);
        Assert.Equal(Rice, Assert.Single(list.UnavailableItems).Item.Id);
    }

    [Fact]
    public void Leaves_for_the_second_site_after_getting_back_from_the_first()
    {
        // Arrange
        SupplierOffer[] offers = [Offer(Apples, Near, 1.00m, miles: 10), Offer(Rice, Far, 1.00m, miles: 20)];

        // Act
        ShoppingList list = Plan([Request(Apples), Request(Rice)], offers);

        // Assert: Far has less time to spare, as it takes longer to get to.
        Assert.Equal([Far, Near], list.Stops.Select(stop => stop.Lines[0].Offer.SiteId));
        Assert.Equal(At(13, 0), list.Stops[0].Trip.BackAt);
        Assert.Equal(At(13, 0), list.Stops[1].Trip.LeaveAt);
    }

    [Fact]
    public void Fits_in_another_site_while_waiting_for_one_to_open()
    {
        // Arrange: Far closes first, but does not open until 16:00.
        (int SiteId, OperationalTime Period)[] hours =
            [(Far, Period(DayOfWeek.Wednesday, 16, DayOfWeek.Wednesday, 17)), Open(Near, DayOfWeek.Wednesday)];
        SupplierOffer[] offers = [Offer(Apples, Near, 1.00m, miles: 10), Offer(Rice, Far, 1.00m, miles: 10)];

        // Act
        ShoppingList list = Plan([Request(Apples), Request(Rice)], offers, hours);

        // Assert
        Assert.Equal([Near, Far], list.Stops.Select(stop => stop.Lines[0].Offer.SiteId));
    }

    [Fact]
    public void Gives_the_latest_time_to_leave_for_a_site_that_never_closes()
    {
        // Arrange
        (int SiteId, OperationalTime Period)[] hours = [(Near, Period(DayOfWeek.Monday, 0, DayOfWeek.Monday, 0))];

        // Act
        ShoppingList list = Plan([Request(Apples, neededInDays: 0)], [Offer(Apples, Near, 1.00m, miles: 10)], hours);

        // Assert: 30 minutes before the end of the day it is needed.
        Assert.Equal(At(23, 30), Assert.Single(list.Stops).Trip.LeaveBy);
    }

    [Fact]
    public void Finds_no_opening_when_the_site_is_never_open_for_long_enough()
    {
        // Act
        SiteVisit? visit = ShoppingListPlanner.NextOpening(
            [Period(DayOfWeek.Monday, 8, DayOfWeek.Monday, 9)], Now, TimeSpan.FromMinutes(61));

        // Assert
        Assert.Null(visit);
    }

    [Fact]
    public void Calculates_profit_margin_from_the_discounted_price()
    {
        // Act
        ShoppingList list = Plan([Request(Apples)], [Offer(Apples, Near, 2.00m, miles: 1, discountPercent: 50)]);

        // Assert
        Assert.Equal(75m, Assert.Single(Assert.Single(list.Stops).Lines).ProfitMarginPercent);
    }

    private static ShoppingList Plan(RequestedItem[] items, SupplierOffer[] offers, (int SiteId, OperationalTime Period)[]? hours = null) =>
        ShoppingListPlanner.Plan(
            1,
            items,
            offers,
            (hours ?? offers.Select(offer => offer.SiteId).Distinct().Select(site => Open(site, DayOfWeek.Wednesday)).ToArray())
            .ToLookup(site => site.SiteId, site => site.Period),
            Now,
            Settings);

    private static RequestedItem Request(int itemId, int quantity = 1, int neededInDays = 3) =>
        new RequestedItem { Id = itemId, Quantity = quantity, NeededBy = Now.Date.AddDays(neededInDays), RetailPrice = 4.00m };

    private static SupplierOffer Offer(int itemId, int siteId, decimal price, decimal miles, decimal discountPercent = 0) =>
        new SupplierOffer
        {
            ItemId = itemId, SiteId = siteId, Price = price, DistanceMiles = miles, DiscountPercent = discountPercent
        };

    private static DateTime At(int hour, int minute) => Now.Date.AddHours(hour).AddMinutes(minute);

    private static (int SiteId, OperationalTime Period) Open(int siteId, DayOfWeek weekday, int closesAt = 18) =>
        (siteId, Period(weekday, 8, weekday, closesAt));

    private static OperationalTime Period(DayOfWeek opens, int opensAt, DayOfWeek closes, int closesAt) =>
        new OperationalTime
        {
            Opening = new WeekdayTime(opens, new TimeOnly(opensAt, 0)),
            Closing = new WeekdayTime(closes, new TimeOnly(closesAt, 0))
        };
}
