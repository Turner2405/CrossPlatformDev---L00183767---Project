using CommunityToolkit.Maui.Views;
using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Popups;

public partial class MeasurementPopup : Popup
{
    private readonly MeasurementViewModel _viewModel = new();

    public MeasurementPopup()
    {
        InitializeComponent();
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