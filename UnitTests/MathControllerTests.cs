using Xunit;
using Moq;
using MathMicroservice.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace UnitTests
{
    public class MathControllerTests
    {
        [Theory]
        [InlineData(5, 3, 8)]
        [InlineData(0, 0, 0)]
        [InlineData(-5, -5, -10)]
        [InlineData(100, -50, 50)]
        public void Add_ReturnsCorrectSum(int a, int b, int expected)
        {
            // Arrange
            var controller = new MathController();

            // Act
            var result = controller.Add(a, b);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, okResult.Value);
        }

        [Theory]
        [InlineData(10, 4, 6)]
        [InlineData(5, 10, -5)]
        [InlineData(0, 0, 0)]
        [InlineData(-10, -5, -5)]
        public void Subtract_ReturnsCorrectDifference(int a, int b, int expected)
        {
            // Arrange
            var controller = new MathController();

            // Act
            var result = controller.Subtract(a, b);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, okResult.Value);
        }

        [Theory]
        [InlineData(5, 5, 25)]
        [InlineData(10, 0, 0)]
        [InlineData(-5, 5, -25)]
        [InlineData(-2, -3, 6)]
        public void Multiply_ReturnsCorrectProduct(int a, int b, int expected)
        {
            // Arrange
            var controller = new MathController();

            // Act
            var result = controller.Multiply(a, b);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, okResult.Value);
        }
    }
}
