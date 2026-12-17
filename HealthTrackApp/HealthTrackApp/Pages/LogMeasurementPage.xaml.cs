using HealthTrackApp.Popups;   
using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.ViewModels;
using HealthTrackApp.Data;
namespace HealthTrackApp.Pages;

public partial class LogMeasurementPage : ContentPage
{
	private readonly ProfileViewModel _viewModel = new();
    public LogMeasurementPage()
	{
		InitializeComponent();
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadProfileAsync();
        await _viewModel.LoadMeasurementsAsync();
        await _viewModel.LoadPreviousMeasurementsAsync();
    }
    private async void OnLogMeasurementClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new MeasurementPopup());

        await _viewModel.LoadMeasurementsAsync();
        await _viewModel.LoadPreviousMeasurementsAsync();
    }


}