using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Popups;
namespace HealthTrackApp.Pages;

public partial class ActivitesPage : ContentPage
{
	public ActivitesPage()
	{
		InitializeComponent();
	}
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }
    private async void OnLogActivityClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new LogActivityPopup());
    }
}