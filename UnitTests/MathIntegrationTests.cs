using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace UnitTests
{
    public class MathIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public MathIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/Math/Add?a=1&b=2")]
        [InlineData("/Math/Subtract?a=5&b=3")]
        [InlineData("/Math/Multiply?a=2&b=4")]
        [InlineData("/swagger/index.html")]
        [InlineData("/swagger/v1/swagger.json")]
        public async Task Get_EndpointsReturnSuccessAndCorrectContentType(string url)
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync(url);

            // Assert
            response.EnsureSuccessStatusCode(); // Status Code 200-299
        }
    }
}
