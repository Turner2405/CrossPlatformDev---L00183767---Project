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
}