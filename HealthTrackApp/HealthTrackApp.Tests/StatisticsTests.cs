using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Tests
{
    [TestClass]
    public class StatisticsTests
    {
        [TestMethod]
        public void TestCalculateTotalSteps()
        {
            double[] steps = { 1000, 2000, 3000 };

            double result = HealthTrackApp.Services.HealthCalculations.CalculateTotalSteps(steps);

            Assert.AreEqual(6000, result);
        }
        [TestMethod]
        public void TestCalculateAverageSteps()
        {
            double[] steps = { 1000, 2000, 3000 };

            double result = HealthTrackApp.Services.HealthCalculations.CalculateAverageSteps(steps);

            Assert.AreEqual(2000, result);
        }
    }
}
