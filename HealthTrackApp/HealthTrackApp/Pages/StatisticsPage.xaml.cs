namespace HealthTrackApp.Pages;

public partial class StatisticsPage : ContentPage
{
	public StatisticsPage()
	{
		InitializeComponent();

        StepsChart.Drawable = new StepsChartDrawable();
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

    private void OnWeekButtonClicked(object sender, EventArgs e)
    {
        SetActiveButton(WeekButton);
        //StepsChart.Drawable = new StepsChartDrawable(); // Update chart for week
    }

    private void OnMonthButtonClicked(object sender, EventArgs e)
    {
        SetActiveButton(MonthButton);
        //StepsChart.Drawable = new StepsChartDrawable(); // Update chart for month
    }

    private void OnYearButtonClicked(object sender, EventArgs e)
    {
        SetActiveButton(YearButton);
        //StepsChart.Drawable = new StepsChartDrawable(); // Update chart for year
    }

    private void OnAllTimeButtonClicked(object sender, EventArgs e)
    {
        SetActiveButton(AllTimeButton);
        //StepsChart.Drawable = new StepsChartDrawable(); // Update chart for all time
    }
}