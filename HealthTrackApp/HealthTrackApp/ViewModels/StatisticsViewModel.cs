using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Services;

namespace HealthTrackApp.ViewModels;

public enum StatisticsPeriod
{
    Week,
    Month,
    Year,
    AllTime
}

public partial class StatisticsViewModel : ObservableObject
{
    private readonly HealthDataService service = new();

    [ObservableProperty]
    public partial string TotalSteps { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DailyAverage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PeriodText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string MostActiveDay { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string GoalInsight { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ChartTitle { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ChartDescription { get; set; } = string.Empty;

    public string[] ChartLabels { get; private set; } = [];

    public double[] ChartValues { get; private set; } = [];

    public async Task LoadStatisticsAsync(StatisticsPeriod period)
    {
        DateTime today = DateTime.Today;

        var measurements = await service.GetMeasurementsAsync();

        var steps = measurements
            .Where(m => m.MeasurementTypeId == 3 &&
                        m.RecordedAt.Date <= today)
            .OrderBy(m => m.RecordedAt)
            .ToList();

        DateTime currentMonth = new DateTime(today.Year, today.Month, 1);

        DateTime startDate = period switch
        {
            StatisticsPeriod.Week => today.AddDays(-6),
            StatisticsPeriod.Month => today.AddDays(-29),
            StatisticsPeriod.Year => currentMonth.AddMonths(-11),
            _ => steps.FirstOrDefault()?.RecordedAt.Date ?? today
        };

        var filtered = steps
            .Where(m => m.RecordedAt.Date >= startDate)
            .ToList();

        double total = HealthCalculations.CalculateTotalSteps(
                filtered.Select(m => m.Value));

        double average = HealthCalculations.CalculateAverageSteps(
                filtered.Select(m => m.Value));

        TotalSteps = $"{total:N0}";

        DailyAverage = filtered.Count > 0
            ? $"{average:N0}"
            : "-";

        PeriodText = period switch
        {
            StatisticsPeriod.Week => "Last 7 days",
            StatisticsPeriod.Month => "Last 30 days",
            StatisticsPeriod.Year => "Last 12 months",
            _ => "All time"
        };

        var bestDay = filtered
            .OrderByDescending(m => m.Value)
            .FirstOrDefault();

        MostActiveDay = bestDay == null
            ? "No steps recorded in this period."
            : $"Most active day: {bestDay.RecordedAt:dd/MM/yyyy}";

        var goals = await service.GetGoalsAsync();

        var goal = goals.FirstOrDefault(g =>
            g.MeasurementTypeId == 3 &&
            g.Period == GoalPeriod.Daily);

        if (goal != null && filtered.Count > 0)
        {
            GoalInsight = average >= goal.TargetValue
                ? $"Your recorded daily average reached your current goal of {goal.TargetValue:N0} steps."
                : $"Your current daily goal is {goal.TargetValue:N0} steps.";
        }
        else
        {
            GoalInsight = string.Empty;
        }

        BuildChart(filtered, startDate, today, period);
    }

    private void BuildChart(
        List<HealthMeasurement> measurements,
        DateTime startDate,
        DateTime today,
        StatisticsPeriod period)
    {
        var labels = new List<string>();
        var values = new List<double>();

        bool yearly = period == StatisticsPeriod.AllTime &&
            startDate < new DateTime(today.Year, today.Month, 1).AddMonths(-11);

        DateTime date = startDate;

        if (yearly)
        {
            date = new DateTime(startDate.Year, 1, 1);
            ChartTitle = "Yearly Steps";
            ChartDescription = "Steps recorded each year";
        }
        else if (period == StatisticsPeriod.Week)
        {
            ChartTitle = "Daily Steps";
            ChartDescription = "Steps recorded each day";
        }
        else if (period == StatisticsPeriod.Month)
        {
            ChartTitle = "Weekly Steps";
            ChartDescription = "Steps recorded in 7-day intervals";
        }
        else
        {
            date = new DateTime(startDate.Year, startDate.Month, 1);
            ChartTitle = "Monthly Steps";
            ChartDescription = "Steps recorded each month";
        }

        while (date <= today)
        {
            DateTime nextDate;

            if (yearly)
            {
                nextDate = date.AddYears(1);
                labels.Add(date.ToString("yyyy"));
            }
            else if (period == StatisticsPeriod.Week)
            {
                nextDate = date.AddDays(1);
                labels.Add(date.ToString("ddd"));
            }
            else if (period == StatisticsPeriod.Month)
            {
                nextDate = date.AddDays(7);
                labels.Add(date.ToString("dd/MM"));
            }
            else
            {
                nextDate = date.AddMonths(1);
                labels.Add(date.ToString("MMM"));
            }

            values.Add(measurements
                .Where(m => m.RecordedAt.Date >= date &&
                            m.RecordedAt.Date < nextDate)
                .Sum(m => m.Value));

            date = nextDate;
        }

        ChartLabels = labels.ToArray();
        ChartValues = values.ToArray();
    }
}