using Microsoft.AspNetCore.Mvc.Testing;
using ProcurementAssistant;

namespace ProcurementAssistantTests
{
    public class AccountControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public AccountControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            
            _client = factory.CreateClient();
        }

        [Fact]
        public void Test1()    
        {
            // Arrange

            // Act

            // Assert
        }
    }
}
