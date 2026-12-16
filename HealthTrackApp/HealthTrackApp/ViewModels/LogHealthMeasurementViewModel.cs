using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Services;

namespace HealthTrackApp.ViewModels;

public partial class LogHealthMeasurementViewModel : ObservableObject
{
    private readonly HealthDataService service = new();
    private readonly int measurementTypeId;

    public string Title { get; set; }
    public string Unit { get; set; }

    [ObservableProperty]
    public partial string Value { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime SelectedDate { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial string Message { get; set; } = string.Empty;

    public LogHealthMeasurementViewModel(
        int measurementTypeId, string title, string unit)
    {
        this.measurementTypeId = measurementTypeId;
        Title = title;
        Unit = unit;
    }

    public async Task<bool> SaveMeasurementAsync()
    {
        System.Diagnostics.Debug.WriteLine($"Value: {Value}");
        System.Diagnostics.Debug.WriteLine($"Type ID: {measurementTypeId}");
        if (!double.TryParse(Value, out double result) ||
            !double.IsFinite(result) || result < 0)
        {
            Message = "Enter a valid value.";
            return false;
        }

        try
        {
            await service.SaveMeasurementAsync(
                measurementTypeId, result, SelectedDate);

            return true;
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            return false;
        }
    }
}