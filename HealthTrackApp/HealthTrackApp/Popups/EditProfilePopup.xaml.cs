using CommunityToolkit.Maui.Views;
using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Popups;

public partial class EditProfilePopup : Popup
{
    private readonly ProfileViewModel viewModel;

    public EditProfilePopup(ProfileViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        FirstNameEntry.Text = viewModel.User.FirstName;
        LastNameEntry.Text = viewModel.User.LastName;
        EmailEntry.Text = viewModel.User.Email;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FirstNameEntry.Text) ||
            string.IsNullOrWhiteSpace(LastNameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            ErrorLabel.Text = "Please complete all fields.";
            ErrorLabel.IsVisible = true;
            return;
        }

        await viewModel.SaveProfileAsync(
            FirstNameEntry.Text.Trim(),
            LastNameEntry.Text.Trim(),
            EmailEntry.Text.Trim());

        await CloseAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}