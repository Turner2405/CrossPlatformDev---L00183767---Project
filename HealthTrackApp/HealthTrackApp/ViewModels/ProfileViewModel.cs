using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Models;
using HealthTrackApp.Data;

namespace HealthTrackApp.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        [ObservableProperty]
        private UserProfile user = new();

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
        }
    }
}
