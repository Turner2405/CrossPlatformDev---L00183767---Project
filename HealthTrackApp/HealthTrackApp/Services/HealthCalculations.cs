using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Services
{
    public static class HealthCalculations
    {
        public static double CalculateGoalProgress(double? currentValue, double? targetValue)
        { 

            return targetValue > 0 ? Math.Clamp(currentValue.GetValueOrDefault() / targetValue.GetValueOrDefault(), 0, 1) : 0;
        }
        public static double CalculateAverageSleep(IEnumerable<double> hours)
        {
            return hours.DefaultIfEmpty(0).Average();
        }

        public static int CalculateSleepMinutes(double hours)
        {
            return (int)Math.Round(hours * 60);
        }
        public static double ConvertWeight(double kilograms, bool usePounds)
        {
            return usePounds ? kilograms * 2.20462262 : kilograms;
        }

        public static double CalculateMeasurementChange(
            double current, double previous)
        {
            return current - previous;
        }
        public static double CalculateTotalSteps(IEnumerable<double> steps)
        {
            return steps.Sum();
        }

        public static double CalculateAverageSteps(IEnumerable<double> steps)
        {
            return steps.DefaultIfEmpty(0).Average();
        }
        public static bool TryParsePositiveValue(
            string? input, out double value)
        {
            return double.TryParse(input, out value)
                && double.IsFinite(value)
                && value > 0;
        }
    }

}
