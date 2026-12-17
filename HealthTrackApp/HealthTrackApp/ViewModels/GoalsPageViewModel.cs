using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Services;
using HealthTrackApp.Models;

namespace HealthTrackApp.ViewModels
{
    public partial class GoalsPageViewModel : ObservableObject
    {
        private readonly HealthDataService service = new();

        [ObservableProperty]
        public partial List<GoalDisplay> Goals { get; set; } = new();
        [ObservableProperty]
        public partial List<GoalDisplay> FixedGoals { get; set; } = new();
        [ObservableProperty]
        public partial List<GoalDisplay> CustomGoals { get; set; } = new();

        public async Task LoadGoalsAsync()
        {
            var goals = await service.GetGoalsAsync();
            var types = await service.GetMeasurementTypesAsync();
            var measurements = await service.GetMeasurementsAsync();

            foreach (var measurement in measurements.Where(m => m.MeasurementTypeId == 5))
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Sleep: {measurement.Value} | Date: {measurement.RecordedAt}");
            }
            var activties = await service.GetActivitiesAsync();


            Goals = goals.Select(g => new GoalDisplay
            {
                Goal = g,
                Name = types.FirstOrDefault(
                    t => t.Id == g.MeasurementTypeId)?.Name ?? "Unknown",
                CurrentValue = CalculateCurrentValue(g, measurements, activties)
            }).ToList();

            FixedGoals = Goals.Where(g => g.IsFixedGoal)
                .OrderBy(g => g.Goal.MeasurementTypeId)
                .ToList();

            CustomGoals = Goals.Where(g => !g.IsFixedGoal).ToList();
        }
        public async Task DeleteGoalAsync(Goal goal)
        {
            await service.DeleteGoalAsync(goal);
            await LoadGoalsAsync();
        }

        public class GoalDisplay
        {
            public Goal Goal { get; set; } = new();
            public string Name { get; set; } = string.Empty;

            public bool IsFixedGoal => Goal.Period == GoalPeriod.Daily && (Goal.MeasurementTypeId is 3 or 5 or 6);

            public bool CanDelete => !IsFixedGoal;

            public double? CurrentValue { get; set; }

            public bool SupportsProgress =>
                Goal.MeasurementTypeId is 3 or 5 or 6 or 7 or 8;

            public bool CanLogMeasurement => IsFixedGoal && (Goal.MeasurementTypeId is 3 or 6);

            public bool FullWidthEditButton => IsFixedGoal && !CanLogMeasurement;

            public string LogButtonText => Goal.MeasurementTypeId == 3 ? "Log Steps" : "Log Water";
            public double Progress =>
                Goal.TargetValue > 0
                    ? Math.Clamp(
                        CurrentValue.GetValueOrDefault() / Goal.TargetValue, 0, 1)
                    : 0;

            public string ProgressPercentage =>
                CurrentValue.HasValue ? $"{Progress:P0}" : "Unavailable";

            public string Unit => Goal.MeasurementTypeId switch
            {
                1 => UnitPreferences.WeightUnit,
                2 => "cm",
                3 => "steps",
                4 => "BPM",
                5 => "h",
                6 => "ml",
                7 => "min",
                8 => "kcal",
                _ => ""
            };

            public string TargetText =>
                CurrentValue.HasValue
                    ? $"{DisplayValue(CurrentValue.Value):#,0.##} / {DisplayValue(Goal.TargetValue):#,0.##} {Unit}"
                    : $"Target: {DisplayValue(Goal.TargetValue):#,0.##} {Unit}";

            private double DisplayValue(double value)
            {
                return Goal.MeasurementTypeId == 1
                    ? UnitPreferences.ConvertWeight(value)
                    : value;
            }
        }
        private DateTime GetStartDate(GoalPeriod period)
        {
            DateTime today = DateTime.Today;
            return period switch
            {
                GoalPeriod.Daily => today,
                GoalPeriod.Weekly => today.AddDays(-(((int)today.DayOfWeek + 6) % 7)),
                GoalPeriod.Monthly => new DateTime(today.Year, today.Month, 1),
                _ => today
            };
        }
        

        private double? CalculateCurrentValue(Goal goal, List<HealthMeasurement> measurements, List<Activity> activities)
        {

            DateTime startDate = GetStartDate(goal.Period);
            DateTime endDate = DateTime.Today.AddDays(1);

            if (goal.MeasurementTypeId is 7 or 8)
            {
                var records = activities.Where(a => a.RecordedAt >= startDate && a.RecordedAt < endDate).ToList();

                if (records.Count == 0)
                {
                    return null;
                }

                return goal.MeasurementTypeId == 7 ? records.Sum(a => a.DurationMinutes) : records.Sum(a => a.CaloriesBurned);

            }
            var matchingMeasurements = measurements.Where(m => m.MeasurementTypeId == goal.MeasurementTypeId && m.RecordedAt < endDate).ToList();
            if(goal.MeasurementTypeId == 1)
            {
                return matchingMeasurements.OrderByDescending(m => m.RecordedAt).FirstOrDefault()?.Value;
            }
            var periodmeasurements = matchingMeasurements.Where(m => m.RecordedAt >= startDate).ToList();

            if(periodmeasurements.Count == 0)
            {
                return null;
            }
            return periodmeasurements.Sum(m => m.Value);
        }


    }
}
