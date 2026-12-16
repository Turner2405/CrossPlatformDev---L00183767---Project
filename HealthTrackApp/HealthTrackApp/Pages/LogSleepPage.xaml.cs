using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Popups;
namespace HealthTrackApp.Pages;

public partial class LogSleepPage : ContentPage
{
	public LogSleepPage()
	{
		InitializeComponent();
	}
    private async void OnLogSleepClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(
            new LogHealthMeasurementPopup(5, "Log Sleep", "Hours slept"));
    }
}