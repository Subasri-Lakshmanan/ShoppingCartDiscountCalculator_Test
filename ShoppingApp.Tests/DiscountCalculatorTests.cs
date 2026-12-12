using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator;

        public DiscountCalculatorTests()
        {
            calculator = new DiscountCalculator();
        }

        // Test 1: Standard Discount
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discountPercentage = 10;

            // Act
            decimal result = calculator.CalculateFinalPrice(originalPrice, discountPercentage);

            // Assert
            Assert.Equal(900, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discountPercentage = 0;

            // Act
            decimal result = calculator.CalculateFinalPrice(originalPrice, discountPercentage);

            // Assert
            Assert.Equal(1000, result);
        }

        // Test 3: Invalid Discount Exception
        [Fact]
        public void CalculateFinalPrice_WithDiscountAbove100_ThrowsArgumentException()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discountPercentage = 120;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(originalPrice, discountPercentage));

            Assert.Equal("Discount must be between 0 and 100.", exception.Message);
        }
    }
}