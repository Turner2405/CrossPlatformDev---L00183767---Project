using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Services;
using HealthTrackApp.Models;

namespace HealthTrackApp.ViewModels
{
    public partial class ActivityViewModel : ObservableObject
    {
        private readonly HealthDataService service = new();

        [ObservableProperty]
        public partial List<ActivityType> ActivityTypes { get; set; } = new();

        [ObservableProperty]
        public partial ActivityType? SelectedActivityType { get; set; }

        [ObservableProperty]
        public partial string Duration { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Calories { get; set; } = string.Empty;

        [ObservableProperty]
        public partial DateTime SelectedDate { get; set; } = DateTime.Today;

        [ObservableProperty]
        public partial string Message { get; set; } = string.Empty;
        public async Task LoadActivityTypesAsync()
        {
            ActivityTypes = await service.GetActivityTypesAsync();
        }

        public async Task<bool> SaveActivityAsync()
        {
            System.Diagnostics.Debug.WriteLine(
            $"Activity ID: {SelectedActivityType.Id}");

            System.Diagnostics.Debug.WriteLine(
                $"Activity Name: {SelectedActivityType.Name}");
            Message = string.Empty;

            if (SelectedActivityType == null)
            {
                Message = "Select an activity.";
                return false;
            }

            if (!int.TryParse(Duration, out int duration) || duration <= 0)
            {
                Message = "Enter a valid duration.";
                return false;
            }

            if (!double.TryParse(Calories, out double calories) ||
                !double.IsFinite(calories) || calories < 0)
            {
                Message = "Enter valid calories.";
                return false;
            }

            try
            {
                await service.SaveActivityAsync(
                    SelectedActivityType.Id,
                    duration,
                    calories,
                    SelectedDate);

                return true;
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }


    }
    }
