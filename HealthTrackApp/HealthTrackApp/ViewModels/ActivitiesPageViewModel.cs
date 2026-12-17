using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Services;

namespace HealthTrackApp.ViewModels
{
    public partial class ActivitiesPageViewModel : ObservableObject
    {
        private readonly HealthDataService service = new();

        [ObservableProperty]
        public partial List<ActivityLogDisplay> PreviousActivities { get; set; } = new();

        public async Task LoadActivitiesAsync()
        {
            var activities = await service.GetActivitiesAsync();
            var types = await service.GetActivityTypesAsync();

            PreviousActivities = activities.OrderByDescending(a => a.RecordedAt).Select(a => new ActivityLogDisplay
            {
                Activity = a,
                Type = types.FirstOrDefault(
                    t => t.Id == a.ActivityTypeId)
            }).ToList();

        }
    }
    public class ActivityLogDisplay
    {
        public Activity Activity { get; set; } = new();
        public ActivityType? Type { get; set; }

        public string Name => Type?.Name ?? "Unknown";

        public bool IsSport => Type?.Category == ActivityCategory.Sport;

        public string Icon => Activity.ActivityTypeId switch
        {
            1 => "walk.png",
            2 => "run.png",
            4 => "swim.png",
            8 => "bjj.png",
            _ => "workout.png"
        };

        public string DurationText => Activity.DurationMinutes < 60 ? $"{Activity.DurationMinutes} min" : $"{Activity.DurationMinutes / 60} hr {Activity.DurationMinutes % 60} mins";

        public string Details => $"{Name} | {DurationText} | {Activity.CaloriesBurned:0.##} Kcal";
    }
}
