using System.Net;
using System.Net.Http.Json;
using FakeItEasy;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ProcurementAssistant;
using ProcurementAssistant.Services;
using ProcurementAssistant.SupplierCatalogueControllerModels;

namespace ProcurementAssistantTests.Integration.Controllers.Tests;

public class SupplierItemsApiControllerTests
{
    public class Save(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        private const string Url = "/api/suppliers/3/items";

        private static readonly SupplierItemEditViewModel ValidRequest = new SupplierItemEditViewModel
        {
            ItemId = 5, Price = 8.20m, DiscountPercent = 15, IsRetailPricePrinted = true
        };

        // Faked because the real one needs a MySQL server.
        private readonly ISupplierService _supplierService = A.Fake<ISupplierService>();

        [Fact]
        public async Task Should_save_the_item_for_the_supplier_in_the_url()
        {
            // Arrange
            A.CallTo(() => _supplierService.SaveItem(3, ValidRequest)).Returns(true);

            // Act
            HttpResponseMessage response = await CreateClient(signedIn: true).PostAsJsonAsync(Url, ValidRequest);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Should_return_404_when_supplier_or_item_does_not_exist()
        {
            // Arrange
            A.CallTo(() => _supplierService.SaveItem(3, ValidRequest)).Returns(false);

            // Act
            HttpResponseMessage response = await CreateClient(signedIn: true).PostAsJsonAsync(Url, ValidRequest);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Theory]
        [InlineData("""{ "itemId": 5, "price": 0, "discountPercent": 0, "isRetailPricePrinted": false }""")]
        [InlineData("""{ "itemId": 5, "price": 1, "discountPercent": 101, "isRetailPricePrinted": false }""")]
        [InlineData("""{ "itemId": 5, "price": 1, "discountPercent": 0 }""")]
        [InlineData("""{ "price": 1, "discountPercent": 0, "isRetailPricePrinted": false }""")]
        public async Task Should_return_400_when_a_value_is_missing_or_out_of_range(string json)
        {
            // Arrange
            StringContent body = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            HttpResponseMessage response = await CreateClient(signedIn: true).PostAsync(Url, body);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            A.CallTo(_supplierService).MustNotHaveHappened();
        }

        [Fact]
        public async Task Should_return_401_instead_of_the_login_page_when_not_signed_in()
        {
            // Act
            HttpResponseMessage response = await CreateClient(signedIn: false).PostAsJsonAsync(Url, ValidRequest);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            A.CallTo(_supplierService).MustNotHaveHappened();
        }

        private HttpClient CreateClient(bool signedIn) =>
            factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_supplierService);
                if (signedIn)
                {
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, SignedInHandler>("Test", null);
                }
            })).CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }
}
