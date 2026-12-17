using CommunityToolkit.Maui.Extensions;
using HealthTrackApp.Models;
using HealthTrackApp.Popups;
using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Pages;

public partial class GoalsPage : ContentPage
{
    private readonly GoalsPageViewModel _viewModel = new();
	public GoalsPage()
	{
		InitializeComponent();
        BindingContext = _viewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadGoalsAsync(); 
    }

	private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }

	private async void OnAddGoalClicked(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new GoalPopup());
        await _viewModel.LoadGoalsAsync();
    }

    private async void OnEditGoalClicked(object sender, EventArgs e)
    {
        if(sender is Button button && button.CommandParameter is Goal goal)
        {
            await this.ShowPopupAsync(new GoalPopup(goal));
            await _viewModel.LoadGoalsAsync();
        }
        
    }
    private async void OnDeleteGoalClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Goal goal)
        {
            bool confirmed = await DisplayAlertAsync(
                "Delete Goal", "Are you sure?", "Delete", "Cancel");
            if (confirmed)
            {
                await _viewModel.DeleteGoalAsync(goal);
            }
        }
    }

    public async void OnLogGoalClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Goal goal)
        {
            if (goal.MeasurementTypeId == 3)
            {
                await this.ShowPopupAsync(new LogHealthMeasurementPopup(3, "Log Steps", "Daily Step Total"));
            }
            else if (goal.MeasurementTypeId == 6)
            {
                await this.ShowPopupAsync(new LogHealthMeasurementPopup(6, "Log Water Intake", "Daily Water Intake"));
            }
            await _viewModel.LoadGoalsAsync();
        }
    }
       
}