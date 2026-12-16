using CommunityToolkit.Maui.Views;
using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Popups;

public partial class LogHealthMeasurementPopup : Popup
{
    private readonly LogHealthMeasurementViewModel _viewModel;

    public LogHealthMeasurementPopup(
        int measurementTypeId, string title, string unit)
    {
        InitializeComponent();

        _viewModel = new(measurementTypeId, title, unit);
        BindingContext = _viewModel;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (await _viewModel.SaveMeasurementAsync())
        {
            await CloseAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}