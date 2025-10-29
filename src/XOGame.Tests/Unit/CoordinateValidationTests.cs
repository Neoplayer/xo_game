using System;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class CoordinateValidationTests
    {
        private readonly ValidationService _validationService;

        public CoordinateValidationTests()
        {
            _validationService = new ValidationService();
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(0, 1)]
        [InlineData(0, 2)]
        [InlineData(1, 0)]
        [InlineData(1, 1)]
        [InlineData(1, 2)]
        [InlineData(2, 0)]
        [InlineData(2, 1)]
        [InlineData(2, 2)]
        public void ValidationService_IsValidCoordinate_ValidCoordinates_ShouldReturnTrue(int row, int col)
        {
            // Act & Assert
            Assert.True(_validationService.IsValidCoordinate(row, col));
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(3, 0)]
        [InlineData(0, 3)]
        [InlineData(-1, -1)]
        [InlineData(3, 3)]
        [InlineData(4, 4)]
        [InlineData(-2, -2)]
        public void ValidationService_IsValidCoordinate_InvalidCoordinates_ShouldReturnFalse(int row, int col)
        {
            // Act & Assert
            Assert.False(_validationService.IsValidCoordinate(row, col));
        }

        [Fact]
        public void ValidationService_IsValidCoordinate_BoundaryValues_ShouldHandleCorrectly()
        {
            // Act & Assert - Test boundary values
            Assert.False(_validationService.IsValidCoordinate(-1, 0)); // Just below minimum
            Assert.True(_validationService.IsValidCoordinate(0, 0));   // Minimum valid
            Assert.True(_validationService.IsValidCoordinate(2, 2));   // Maximum valid
            Assert.False(_validationService.IsValidCoordinate(3, 3));  // Just above maximum
        }
    }
}
