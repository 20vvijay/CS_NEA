using System.Net;
using System.Text.RegularExpressions;
using FakeItEasy;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ProcurementAssistant;
using ProcurementAssistant.CommonModels;
using ProcurementAssistant.Models;
using ProcurementAssistant.Services;

namespace ProcurementAssistantTests.Integration.Controllers.Tests;

// Checks that errors found on the server reach the page the user sees.
public class PageErrorTests
{
    public class Login(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        [Fact]
        public async Task Should_show_an_error_for_each_field_left_blank()
        {
            // Arrange
            HttpClient client = CreateClient(factory);

            // Act
            string html = await PostFormAsync(client, "/Account/Login", new() { ["Username"] = "", ["Password"] = "" });

            // Assert
            Assert.Contains("Username is required.", html);
            Assert.Contains("Password is required.", html);
        }

        [Fact]
        public async Task Should_show_an_error_when_the_login_is_wrong()
        {
            // Arrange
            HttpClient client = CreateClient(factory);

            // Act
            string html = await PostFormAsync(client, "/Account/Login", new() { ["Username"] = "nobody", ["Password"] = "wrong" });

            // Assert
            Assert.Contains("Invalid username or password.", html);
        }
    }

    public class CreateProcurementRequest(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        [Fact]
        public async Task Should_show_each_error_in_the_row_it_belongs_to()
        {
            // Arrange
            HttpClient client = CreateClient(factory);

            // Act
            string html = await PostFormAsync(client, "/ProcurementRequest", new()
            {
                ["Items[0].Id"] = "1", ["Items[0].StockRemaining"] = "", ["Items[0].Quantity"] = "1",
                ["Items[1].Id"] = "2", ["Items[1].StockRemaining"] = "-1", ["Items[1].Quantity"] = "0"
            }, "/ProcurementRequest/SaveAndGetId");

            // Assert
            Assert.Matches("""data-valmsg-for="Items\[1\].StockRemaining"[^>]*>Stock must be between 0 and 100000.<""", html);
            Assert.Matches("""data-valmsg-for="Items\[1\].Quantity"[^>]*>Quantity must be between 1 and 100000.<""", html);
            Assert.DoesNotMatch("""data-valmsg-for="Items\[0\][^>]*>[^<]""", html);
        }
    }

    public class ErrorPage(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        [Fact]
        public async Task Should_be_shown_when_the_page_does_not_exist()
        {
            // Act
            HttpResponseMessage response = await CreateClient(factory).GetAsync("/no-such-page");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
        }

        [Theory]
        [InlineData("/SupplierItems?supplierId=abc")]
        [InlineData("/ProcurementRequest/ShoppingList/abc")]
        public async Task Should_list_the_validation_errors_when_the_address_has_a_bad_value(string url)
        {
            // Act
            HttpResponseMessage response = await CreateClient(factory).GetAsync(url);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("The value 'abc' is not valid", WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        }

        [Fact]
        public async Task Should_not_replace_an_empty_response_from_the_api()
        {
            // Act
            HttpResponseMessage response = await CreateClient(factory).GetAsync("/api/no-such-endpoint");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Empty(await response.Content.ReadAsStringAsync());
        }
    }

    // The services are faked because the real ones need a MySQL server.
    private static HttpClient CreateClient(WebApplicationFactory<Program> factory)
    {
        IItemService itemService = A.Fake<IItemService>();
        A.CallTo(() => itemService.GetItems()).Returns([new Item { Id = 1 }, new Item { Id = 2 }]);

        return factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(itemService);
            services.AddSingleton(A.Fake<IUserService>());
            services.AddSingleton(A.Fake<ISupplierService>());
            services.AddSingleton(A.Fake<IShoppingListService>());
            services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, SignedInHandler>("Test", null);
        })).CreateClient();
    }

    // Opens the page with the form first, because the post needs that form's antiforgery token.
    private static async Task<string> PostFormAsync(
        HttpClient client, string pageUrl, Dictionary<string, string> values, string? postUrl = null)
    {
        string page = await client.GetStringAsync(pageUrl);
        values["__RequestVerificationToken"] =
            Regex.Match(page, """name="__RequestVerificationToken"[^>]*value="([^"]+)""").Groups[1].Value;

        HttpResponseMessage response = await client.PostAsync(postUrl ?? pageUrl, new FormUrlEncodedContent(values));
        return await response.Content.ReadAsStringAsync();
    }
}
