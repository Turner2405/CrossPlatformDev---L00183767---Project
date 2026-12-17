using CommunityToolkit.Maui.Views;
using HealthTrackApp.ViewModels;
using HealthTrackApp.Models;

namespace HealthTrackApp.Popups;

public partial class GoalPopup : Popup
{
    private readonly GoalViewModel _viewModel = new();
    private readonly Goal? _goal;

    public GoalPopup(Goal? goal = null)
    {
        InitializeComponent();

        _goal = goal;
        BindingContext = _viewModel;

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        await _viewModel.LoadMeasurementTypesAsync();

        if (_goal != null)
        {
            _viewModel.LoadGoal(_goal);
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (await _viewModel.SaveGoalAsync())
        {
            await CloseAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await CloseAsync();
    }
}