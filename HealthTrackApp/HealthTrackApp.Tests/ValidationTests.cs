using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Tests
{
    [TestClass]
    public class ValidationTests
    {
        [TestMethod]
        public void NegativeMeasurementValues_ShouldReturnFalse()
        {
            // Arrange
            string negativeHeight = "-170";
            string negativeWeight = "-70";

            bool result = HealthTrackApp.Services.HealthCalculations.TryParsePositiveValue(negativeHeight, out double heightValue);

            Assert.IsFalse(result);
        }
        [TestMethod]
        public void NonNumericMeasurementValues_ShouldReturnFalse()
        {
            // Arrange
            string nonNumericHeight = "abc";
            string nonNumericWeight = "xyz";
            bool result = HealthTrackApp.Services.HealthCalculations.TryParsePositiveValue(nonNumericHeight, out double heightValue);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ZeroMeasurementValues_ShouldReturnFalse()
        {
            // Arrange
            string zeroHeight = "0";
            string zeroWeight = "0";
            bool result = HealthTrackApp.Services.HealthCalculations.TryParsePositiveValue(zeroHeight, out double heightValue);
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidPositiveValues_ShouldReturnTrue()
        {
            // Arrange
            string validHeight = "170";
            string validWeight = "70";
            bool result = HealthTrackApp.Services.HealthCalculations.TryParsePositiveValue(validHeight, out double heightValue);
            Assert.IsTrue(result);
        }

    }
}
