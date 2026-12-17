using Android.App;
using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Data;
using HealthTrackApp.Models;
using HealthTrackApp.Services;
using Xamarin.Google.Crypto.Tink.Signature;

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

        [ObservableProperty]
        public partial List<MeasurementLogDisplay> PreviousMeasurements { get; set; } = new();

        [ObservableProperty]
        public partial string WeightChangeText { get; set; } = string.Empty;

        private readonly HealthTrackDB Database = new();
        private readonly HealthDataService service = new();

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
        public async Task LoadPreviousMeasurementsAsync()
        {
            var measurements = (await service.GetMeasurementsAsync())
                .Where(m => m.MeasurementTypeId is 1 or 2 )
                .OrderByDescending(m => m.RecordedAt)
                .ToList();
            PreviousMeasurements = measurements.Select(m => 
            {
                var previous = measurements.FirstOrDefault(p => p.MeasurementTypeId == m.MeasurementTypeId && p.RecordedAt < m.RecordedAt);

                return new MeasurementLogDisplay
                {
                    Measurement = m,
                    Change = previous == null ? null : m.Value - previous.Value
                };
            }).ToList();

            WeightChangeText = PreviousMeasurements.FirstOrDefault(m => m.Measurement.MeasurementTypeId == 1)?.ChangeText ?? "";
        }
        public class MeasurementLogDisplay
        {
            public HealthMeasurement Measurement { get; set; } = new();

            public string Name =>
                Measurement.MeasurementTypeId == 1 ? "Weight" : "Height";

            public string Unit =>
                Measurement.MeasurementTypeId == 1 ? "kg" : "cm";

            public string Icon =>
                Measurement.MeasurementTypeId == 1
                    ? "weight.png"
                    : "ruler.png";

            public string DisplayText =>
            $"{Name} | {Measurement.Value:0.##} {Unit} | {ChangeText}";

            public double? Change { get; set; }

            public string ChangeText => Change.HasValue ? $"{Change.Value:+0.##;-0.##;0} {Unit}" : "";
        }
    }
}
