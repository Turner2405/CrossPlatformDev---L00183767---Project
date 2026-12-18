using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Services;


namespace HealthTrackApp.ViewModels
{
    public partial class SleepPageViewModel : ObservableObject
    {
        private readonly HealthDataService service = new();

        [ObservableProperty]
        public partial List<SleepLogDisplay> SleepRecords { get; set; } = new();

        [ObservableProperty]
        public partial string AverageHours { get; set; } = "-";

        [ObservableProperty]
        public partial string AverageMinutes { get; set; } = "-";

        [ObservableProperty]
        public partial string GoalText { get; set; } = string.Empty;

        public async Task LoadSleepAsync()
        {
            var measurements = await service.GetMeasurementsAsync();

            var sleep = measurements
                .Where(m => m.MeasurementTypeId == 5)
                .OrderByDescending(m => m.RecordedAt)
                .ToList();

            SleepRecords = sleep.Select(m => new SleepLogDisplay
            {
                Measurement = m
            }).ToList();

            if (sleep.Count > 0)
            {
                double average = HealthCalculations.CalculateAverageSleep(
                    sleep.Select(m => m.Value));

                int totalMinutes =
                    HealthCalculations.CalculateSleepMinutes(average);

                AverageHours = (totalMinutes / 60).ToString();
                AverageMinutes = (totalMinutes % 60).ToString("00");
            }
            else
            {
                AverageHours = "0";
                AverageMinutes = "00";
            }

            var goals = await service.GetGoalsAsync();

            var goal = goals.FirstOrDefault(g =>
                g.MeasurementTypeId == 5 &&
                g.Period == GoalPeriod.Daily);

            GoalText = goal == null
                ? "No sleep goal"
                : $"Goal: {goal.TargetValue:0.##} hours";
        }
    }

    public class SleepLogDisplay
    {
        public HealthMeasurement Measurement { get; set; } = new();

        private int TotalMinutes =>
            (int)Math.Round(Measurement.Value * 60);

        public string DisplayText =>
            $"{TotalMinutes / 60} hrs {TotalMinutes % 60:00} mins";
    }
}

