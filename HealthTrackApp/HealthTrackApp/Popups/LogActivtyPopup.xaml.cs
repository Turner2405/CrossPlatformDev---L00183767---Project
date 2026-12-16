using CommunityToolkit.Maui.Views;
using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Popups;

public partial class LogActivityPopup : Popup
{
    private readonly ActivityViewModel _viewModel = new();

    public LogActivityPopup()
    {
        InitializeComponent();
        BindingContext = _viewModel;

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        await _viewModel.LoadActivityTypesAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (await _viewModel.SaveActivityAsync())
        {
            await CloseAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}