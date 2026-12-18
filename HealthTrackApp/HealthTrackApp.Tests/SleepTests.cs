using HealthTrackApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Tests
{
    [TestClass]
    public class SleepTests
    {
        [TestMethod]
        public void CalculateAverageSleep_ShouldReturnCorrectAverage()
        {
            // Arrange
            var hours = new List<double> { 7.5, 8.0, 6.5, 9.0 };
            // Act
            double average = HealthCalculations.CalculateAverageSleep(hours);
            // Assert
            Assert.AreEqual(7.75, average);
        }

        [TestMethod]
        public void CalculateSleepMinutes_ShouldReturnCorrectValue()
        {
            // Arrange
            double hours = 7.5;
            // Act
            int minutes = HealthCalculations.CalculateSleepMinutes(hours);
            // Assert
            Assert.AreEqual(450, minutes);
        }

        [TestMethod]
        public void CalculateAverageSleep_EmptyList_ShouldReturnZero()
        {
            // Arrange
            var hours = new List<double>();
            // Act
            double average = HealthCalculations.CalculateAverageSleep(hours);
            // Assert
            Assert.AreEqual(0.0, average);
        }
    }
}
