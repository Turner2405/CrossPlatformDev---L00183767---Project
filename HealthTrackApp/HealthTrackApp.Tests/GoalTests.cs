using HealthTrackApp.Services;

namespace HealthTrackApp.Tests
{
    [TestClass]
    public sealed class GoalTests   
    {
        [TestMethod]
        public void PartialGoalProgressCalculation_ShouldReturnCorrectValue()
        {
            // Arrange
            double? currentValue = 50;
            double? targetValue = 100;
            // Act
            double progress = HealthCalculations.CalculateGoalProgress(currentValue, targetValue);
            // Assert
            Assert.AreEqual(0.5, progress);
        }


        [TestMethod]
        public void ZeroTargetValue_ShouldReturnZeroProgress()
        {
            // Arrange
            double? currentValue = 50;
            double? targetValue = 0;
            // Act
            double progress = HealthCalculations.CalculateGoalProgress(currentValue, targetValue);
            // Assert
            Assert.AreEqual(0, progress);
        }

        [TestMethod]
        public void NegativeTargetValue_ShouldReturnZeroProgress()
        {
            // Arrange
            double? currentValue = 50;
            double? targetValue = -100;
            // Act
            double progress = HealthCalculations.CalculateGoalProgress(currentValue, targetValue);
            // Assert
            Assert.AreEqual(0, progress);
        }

        [TestMethod]
        public void CurrentValueExceedsTarget_ShouldClampToOne()
        {
            // Arrange
            double? currentValue = 150;
            double? targetValue = 100;
            // Act
            double progress = HealthCalculations.CalculateGoalProgress(currentValue, targetValue);
            // Assert
            Assert.AreEqual(1, progress);
        }
    }
}
