using HealthTrackApp.ViewModels;
namespace HealthTrackApp.Pages;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel _viewModel = new();
    private StatisticsPeriod selectedPeriod = StatisticsPeriod.Week;   
    public StatisticsPage()
	{
		InitializeComponent();
        BindingContext = _viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshStatisticsAsync();
    }

    private async Task RefreshStatisticsAsync()
    {
        await _viewModel.LoadStatisticsAsync(selectedPeriod);

        StepsChart.Drawable = new StepsChartDrawable(
            _viewModel.ChartLabels,
            _viewModel.ChartValues);

        StepsChart.Invalidate();
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }

    private void SetActiveButton(Button activeButton)
    {
        // Implementation for setting active button
        Button[] buttons = { WeekButton, MonthButton, YearButton, AllTimeButton };

        Color activeTextColor = Colors.White; // Active button color
        Color inactiveTextColor = (Color)Application.Current.Resources["PrimaryDarkText"]; // Inactive button color

        Color activebackgroundColor = (Color)Application.Current.Resources["PrimaryDark"]; // Active button background color
        Color inactivebackgroundColor = Colors.Transparent;

        foreach (var button in buttons)
        {
            if (button == activeButton)
            {
                button.TextColor = activeTextColor;
                button.BackgroundColor = activebackgroundColor;
            }
            else
            {
                button.TextColor = inactiveTextColor;
                button.BackgroundColor = inactivebackgroundColor;
            }
        }
    }

    private async void OnWeekButtonClicked(object sender, EventArgs e)
    {
        selectedPeriod = StatisticsPeriod.Week;
        SetActiveButton(WeekButton);
        await RefreshStatisticsAsync();
    }

    private async void OnMonthButtonClicked(object sender, EventArgs e)
    {
        selectedPeriod = StatisticsPeriod.Month;
        SetActiveButton(MonthButton);
        await RefreshStatisticsAsync();
    }

    private async void OnYearButtonClicked(object sender, EventArgs e)
    {
        selectedPeriod = StatisticsPeriod.Year;
        SetActiveButton(YearButton);
        await RefreshStatisticsAsync();
    }

    private async void OnAllTimeButtonClicked(object sender, EventArgs e)
    {
        selectedPeriod = StatisticsPeriod.AllTime;
        SetActiveButton(AllTimeButton);
        await RefreshStatisticsAsync();
    }
}