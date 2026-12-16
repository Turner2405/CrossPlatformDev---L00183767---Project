using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Data;

namespace HealthTrackApp.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        [ObservableProperty]
        private UserProfile user = new();

        [ObservableProperty]
        public partial string Height { get; set; } = "";

        [ObservableProperty]
        public partial string Weight { get; set; } = "";

        private readonly HealthTrackDB Database = new();
        public async Task LoadProfileAsync()
        {
            var profile = await Database.GetProfileAsync(); 

            if(profile == null)
            {
                profile = new UserProfile
                {
                    FirstName = "Ryan",
                    LastName = "Turner",
                    Email = "ryan@example.com"
                };

                await Database.SaveProfileAsync(profile);
            }

            User = profile;
            System.Diagnostics.Debug.WriteLine(
                $"User loaded: {User.FullName}, {User.Email}");
        }

        public async Task SaveProfileAsync(
        string firstName, string lastName, string email)
        {
            var profile = new UserProfile
            {
                Id = User.Id,
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            await Database.SaveProfileAsync(profile);

            User = profile;
            await LoadMeasurementsAsync();
        }

        public async Task LoadMeasurementsAsync()
        {
            var measurements = await Database.GetMeasurementsAsync(User.Id);

            var height = measurements.FirstOrDefault(
                m => m.MeasurementTypeId == 2);

            var weight = measurements.FirstOrDefault(
                m => m.MeasurementTypeId == 1);

            Height = height == null
                ? "Not recorded"
                : $"{height.Value:0.##}";

            Weight = weight == null
                ? "Not recorded"
                : $"{weight.Value:0.##}";
        }
    }
}
