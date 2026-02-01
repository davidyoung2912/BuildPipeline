using CostMicroservice.Controllers;
using MathMicroservice.Client;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CostMicroservice.UnitTests
{
    public class CostControllerTests
    {
        [Theory]
        [InlineData(10, 5, 20, 1000)] // 10*5 = 50 area. 50 * 20 cost = 1000
        [InlineData(2, 3, 1.5, 9)] // 2*3 = 6 area. 6 * 1.5 = 9
        public async Task Calculate_ReturnsCorrectCost(int width, int length, decimal costPerUnit, decimal expectedCost)
        {
            // Arrange
            var mockMathClient = new Mock<IMathClient>();
            mockMathClient.Setup(m => m.MultiplyAsync(width, length))
                .ReturnsAsync(width * length);

            var controller = new CostController(mockMathClient.Object);

            // Act
            var result = await controller.Calculate(width, length, costPerUnit);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var cost = Assert.IsType<decimal>(okResult.Value);
            Assert.Equal(expectedCost, cost);
        }
    }
}
