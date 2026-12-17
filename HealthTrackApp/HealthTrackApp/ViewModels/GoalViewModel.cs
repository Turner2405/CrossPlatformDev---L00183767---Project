using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Services;


namespace HealthTrackApp.ViewModels;

public partial class GoalViewModel : ObservableObject
{
    private readonly HealthDataService service = new();
    private int goalId;

    [ObservableProperty]
    public partial List<MeasurementType> MeasurementTypes { get; set; } = new();

    [ObservableProperty]
    public partial MeasurementType? SelectedMeasurementType { get; set; }

    [ObservableProperty]
    public partial string Target { get; set; } = string.Empty;

    [ObservableProperty]
    public partial GoalPeriod SelectedPeriod { get; set; } = GoalPeriod.Daily;

    [ObservableProperty]
    public partial bool CanEditGoalDetails { get; set; } = true;

    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    public GoalPeriod[] Periods => Enum.GetValues<GoalPeriod>();

    public async Task LoadMeasurementTypesAsync()
    {
        var types = await service.GetMeasurementTypesAsync();

        MeasurementTypes = types
            .Where(m => m.Id is 1 or 3 or 5 or 6 or 7 or 8)
            .ToList();
    }

    public async Task<bool> SaveGoalAsync()
    {
        Message = string.Empty;

        if (SelectedMeasurementType == null || !double.TryParse(Target, out double target) || !double.IsFinite(target) || target <= 0)
        {
            Message = "Enter valid goal.";
            return false;
        }
        try
        {
            var goal = new Goal
            {
                Id = goalId,
                MeasurementTypeId = SelectedMeasurementType.Id,
                TargetValue = target,
                Period = SelectedPeriod
            };
            await service.SaveGoalAsync(goal);
            return true;

        }
        catch (Exception ex)
        {
            Message = ex.Message;
            return false;

        }

    }
    public void LoadGoal(Goal goal)
    {
        goalId = goal.Id;

        SelectedMeasurementType = MeasurementTypes.FirstOrDefault(
            m => m.Id == goal.MeasurementTypeId);

        Target = goal.TargetValue.ToString();

        SelectedPeriod = goal.Period;

        CanEditGoalDetails = !(goal.Period == GoalPeriod.Daily &&
            (goal.MeasurementTypeId is 3 or 5 or 6));
    }
}
