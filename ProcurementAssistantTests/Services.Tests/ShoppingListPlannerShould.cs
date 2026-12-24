using ProcurementAssistant.Models;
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
        ShoppingLine line = Assert.Single(Assert.Single(list.Stops).Lines);
        Assert.Equal(Far, line.Offer.SiteId);
        Assert.Equal(1.10m, line.Total);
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
        Assert.Equal("No supplier that sells this is open before it is needed.", Assert.Single(list.UnavailableItems).Reason);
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
            costPerMile: 0.45m);

    private static RequestedItem Request(int itemId, int quantity = 1, int neededInDays = 3) =>
        new RequestedItem { Id = itemId, Quantity = quantity, NeededBy = Now.Date.AddDays(neededInDays), RetailPrice = 4.00m };

    private static SupplierOffer Offer(int itemId, int siteId, decimal price, decimal miles, decimal discountPercent = 0) =>
        new SupplierOffer
        {
            ItemId = itemId, SiteId = siteId, Price = price, DistanceMiles = miles, DiscountPercent = discountPercent
        };

    private static (int SiteId, OperationalTime Period) Open(int siteId, DayOfWeek weekday, int closesAt = 18) =>
        (siteId, Period(weekday, 8, weekday, closesAt));

    private static OperationalTime Period(DayOfWeek opens, int opensAt, DayOfWeek closes, int closesAt) =>
        new OperationalTime
        {
            Opening = new WeekdayTime(opens, new TimeOnly(opensAt, 0)),
            Closing = new WeekdayTime(closes, new TimeOnly(closesAt, 0))
        };
}
