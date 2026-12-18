
using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Data;
using HealthTrackApp.Models;
using HealthTrackApp.Services;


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
        public partial string WeightUnit { get; set; } = "kg";

        [ObservableProperty]
        public partial string WeightWithUnit { get; set; } = string.Empty;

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

            WeightUnit = UnitPreferences.WeightUnit;

            Weight = weight == null
                ? "Not recorded"
                : $"{UnitPreferences.ConvertWeight(weight.Value):0.##}";

            WeightWithUnit = weight == null
                ? "Not recorded"
                : $"{Weight} {WeightUnit}";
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
                    Change = previous == null
                                        ? null
                                        : HealthCalculations.CalculateMeasurementChange(
                                            m.Value, previous.Value)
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
                Measurement.MeasurementTypeId == 1
                    ? UnitPreferences.WeightUnit
                    : "cm";

            public string Icon =>
                Measurement.MeasurementTypeId == 1
                    ? "weight.png"
                    : "ruler.png";

            public string DisplayText =>
                Change.HasValue
                    ? $"{Name} | {DisplayValue:0.##} {Unit} | {ChangeText}"
                    : $"{Name} | {DisplayValue:0.##} {Unit}";
            public double DisplayValue =>
                Measurement.MeasurementTypeId == 1
                    ? UnitPreferences.ConvertWeight(Measurement.Value)
                    : Measurement.Value;

            public double? DisplayChange =>
                Measurement.MeasurementTypeId == 1 && Change.HasValue
                    ? UnitPreferences.ConvertWeight(Change.Value)
                    : Change;

            public double? Change { get; set; }

            public string ChangeText =>
                DisplayChange.HasValue
                    ? $"{DisplayChange.Value:+0.##;-0.##;0} {Unit}"
                    : "";
        }
    }
}
