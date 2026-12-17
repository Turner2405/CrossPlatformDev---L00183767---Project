using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Popups;
using HealthTrackApp.ViewModels;
namespace HealthTrackApp.Pages;

public partial class ActivitesPage : ContentPage
{   
    private readonly ActivitiesPageViewModel _viewModel = new();
    public ActivitesPage()
	{
		InitializeComponent();
        BindingContext = _viewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadActivitiesAsync();
    }
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }
    private async void OnLogActivityClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new LogActivityPopup());

        await _viewModel.LoadActivitiesAsync();
    }
}