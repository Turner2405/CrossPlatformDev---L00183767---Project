using HealthTrackApp.ViewModels;

namespace HealthTrackApp.Pages
{
    public partial class DashBoard : ContentPage
    {
        private readonly DashBoardViewModel _viewModel = new();
        public DashBoard()
        {
            InitializeComponent();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadDashboardAsync();
        }

        private async void OnMeasurementClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("LogMeasurementPage");
        }
        
        private async void OnSleepClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("LogSleepPage");
        }

        private async void OnActivityClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ActivitesPage");
        }

        
    }
}
