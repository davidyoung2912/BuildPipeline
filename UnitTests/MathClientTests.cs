using Microsoft.AspNetCore.Mvc.Testing;
using MathMicroservice.Client;
using Xunit;

namespace UnitTests
{
    public class MathClientTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public MathClientTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Client_CanSubtract()
        {
            // Arrange
            var httpClient = _factory.CreateClient();
            var mathClient = new MathClient(httpClient);

            // Act
            var result = await mathClient.SubtractAsync(20, 5);

            // Assert
            Assert.Equal(15, result);
        }

        [Fact]
        public async Task Client_CanMultiply()
        {
            // Arrange
            var httpClient = _factory.CreateClient();
            var mathClient = new MathClient(httpClient);

            // Act
            var result = await mathClient.MultiplyAsync(7, 6);

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public async Task Client_CanAdd()
        {
            // Arrange
            var httpClient = _factory.CreateClient();
            var mathClient = new MathClient(httpClient);

            // Act
            var result = await mathClient.AddAsync(100, 200);

            // Assert
            Assert.Equal(300, result);
        }
    }
}
