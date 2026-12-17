using HealthTrackApp.ViewModels;
namespace HealthTrackApp.Pages;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
        BindingContext = new SettingsViewModel();
    }

    public async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }
    public async void OnHelpPageClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HelpPage");
    }
    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }
}