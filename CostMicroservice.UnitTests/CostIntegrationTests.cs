using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MathMicroservice.Client;
using Moq;
using Xunit;

namespace CostMicroservice.UnitTests
{
    public class CostIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public CostIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Calculate_EndpointReturnsSuccess()
        {
            // Arrange
            var mockMath = new Mock<IMathClient>();
            mockMath.Setup(m => m.MultiplyAsync(It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(100);

            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace the real MathClient with a mock
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(IMathClient));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddSingleton<IMathClient>(mockMath.Object);
                });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/Cost/Calculate?width=10&length=10&costPerUnit=5");

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Equal("500", content);
        }
    }
}
