using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Services;

namespace HealthTrackApp.ViewModels;

public partial class DashBoardViewModel : ObservableObject
{
    private readonly HealthDataService service = new();

    [ObservableProperty]
    public partial string Greeting { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StepsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StepsGoalText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double StepsProgress { get; set; }

    [ObservableProperty]
    public partial string CaloriesText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double CaloriesProgress { get; set; }

    [ObservableProperty]
    public partial bool HasCaloriesGoal { get; set; }

    [ObservableProperty]
    public partial string SleepHours { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SleepMinutes { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double SleepProgress { get; set; }

    [ObservableProperty]
    public partial string WaterText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string WaterGoalText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double WaterProgress { get; set; }

    [ObservableProperty]
    public partial List<ActivityLogDisplay> RecentActivities { get; set; } = new();

    public async Task LoadDashboardAsync()
    {
        var user = await service.GetProfileAsync();
        var measurements = await service.GetMeasurementsAsync();
        var goals = await service.GetGoalsAsync();
        var activities = await service.GetActivitiesAsync();
        var types = await service.GetActivityTypesAsync();

        Greeting = $"Hello, {user?.FirstName ?? "there"}!";

        var todayMeasurements = measurements
            .Where(m => m.RecordedAt.Date == DateTime.Today)
            .ToList();

        var todayActivities = activities
            .Where(a => a.RecordedAt.Date == DateTime.Today)
            .ToList();

        var steps = todayMeasurements.FirstOrDefault(
            m => m.MeasurementTypeId == 3)?.Value;

        var stepsTarget = GetTarget(goals, 3);

        StepsText = steps.HasValue
            ? $"{steps.Value:#,0}"
            : "-";

        StepsGoalText = stepsTarget.HasValue
            ? $"out of {stepsTarget.Value:#,0}"
            : "No goal";

        StepsProgress = CalculateProgress(steps, stepsTarget);

        double calories = todayActivities.Sum(a => a.CaloriesBurned);

        var caloriesTarget = GetTarget(goals, 8);

        CaloriesText = $"{calories:#,0}";
        CaloriesProgress = CalculateProgress(calories, caloriesTarget);
        HasCaloriesGoal = caloriesTarget.HasValue;

        var sleep = todayMeasurements.FirstOrDefault(
            m => m.MeasurementTypeId == 5)?.Value;

        if (sleep.HasValue)
        {
            int minutes = (int)Math.Round(sleep.Value * 60);

            SleepHours = $"{minutes / 60} hrs";
            SleepMinutes = $"{minutes % 60:00} mins";
        }
        else
        {
            SleepHours = "-";
            SleepMinutes = "No record";
        }

        SleepProgress = CalculateProgress(sleep, GetTarget(goals, 5));

        var water = todayMeasurements.FirstOrDefault(
            m => m.MeasurementTypeId == 6)?.Value;

        var waterTarget = GetTarget(goals, 6);

        WaterText = water.HasValue
            ? $"{water.Value:#,0}"
            : "-";

        WaterGoalText = waterTarget.HasValue
            ? $"of {waterTarget.Value:#,0} ml"
            : "ml";

        WaterProgress = CalculateProgress(water, waterTarget);

        RecentActivities = activities
            .OrderByDescending(a => a.RecordedAt)
            .Take(2)
            .Select(a => new ActivityLogDisplay
            {
                Activity = a,
                Type = types.FirstOrDefault(t => t.Id == a.ActivityTypeId)
            }).ToList();
    }

    private double? GetTarget(List<Goal> goals, int typeId)
    {
        return goals.FirstOrDefault(g =>
            g.MeasurementTypeId == typeId &&
            g.Period == GoalPeriod.Daily)?.TargetValue;
    }

    private double CalculateProgress(double? value, double? target)
    {
        if (!value.HasValue || !target.HasValue || target.Value <= 0)
        {
            return 0;
        }

        return Math.Clamp(value.Value / target.Value, 0, 1);
    }
}