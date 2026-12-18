using Microsoft.VisualStudio.TestTools.UnitTesting;
using HealthTrackApp.Services;

namespace HealthTrackApp.Tests
{
    [TestClass]
    public sealed class MeasurementTests
    {
        [TestMethod]
        public void CalculateMeasurementChange_ShouldReturnCorrectValue()
        {
            // Arrange
            double current = 75;
            double previous = 70;
            // Act
            double change = HealthCalculations.CalculateMeasurementChange(current, previous);
            // Assert
            Assert.AreEqual(5, change);
        }
        [TestMethod]
        public void CalculateMeasurementChange_NegativeChange_ShouldReturnCorrectValue()
        {
            // Arrange
            double current = 65;
            double previous = 70;
            // Act
            double change = HealthCalculations.CalculateMeasurementChange(current, previous);
            // Assert
            Assert.AreEqual(-5, change);
        }
        [TestMethod]
        public void CalculateMeasurementChange_NoChange_ShouldReturnZero()
        {
            // Arrange
            double current = 70;
            double previous = 70;
            // Act
            double change = HealthCalculations.CalculateMeasurementChange(current, previous);
            // Assert
            Assert.AreEqual(0, change);
        }
        [TestMethod]
        public void CalculateConvertWeight_ShouldReturnCorrectValue()
        {
            // Arrange
            double kilograms = 70;
            bool usePounds = true;
            // Act
            double pounds = HealthCalculations.ConvertWeight(kilograms, usePounds);
            // Assert
            Assert.AreEqual(154.324, pounds, 0.001);
        }
        [TestMethod]
        public void CalculateConvertWeight_NoConversion_ShouldReturnCorrectValue()
        {
            // Arrange
            double kilograms = 70;
            bool usePounds = false;
            // Act
            double converted = HealthCalculations.ConvertWeight(kilograms, usePounds);
            // Assert
            Assert.AreEqual(70, converted);
        }
    }

}