using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Popups;
using HealthTrackApp.ViewModels;
namespace HealthTrackApp.Pages;

public partial class LogSleepPage : ContentPage
{
    private readonly SleepPageViewModel _viewModel = new();
	public LogSleepPage()
	{
		InitializeComponent();
        BindingContext = _viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadSleepAsync();
    }
    
    private async void OnLogSleepClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(
            new LogHealthMeasurementPopup(5, "Log Sleep", "Hours slept"));

        await _viewModel.LoadSleepAsync();
    }
}