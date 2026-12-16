namespace HealthTrackApp.Pages;
using HealthTrackApp.ViewModels;
using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Popups;
public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel viewModel = new();
    public ProfilePage()
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadProfileAsync();
        await viewModel.LoadMeasurementsAsync();
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnEditProfileButtonClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new EditProfilePopup(viewModel));
    }
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HelpPage));
    }
    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }
}
