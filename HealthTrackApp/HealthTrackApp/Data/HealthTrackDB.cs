using System;
using System.Collections.Generic;
using System.Text;
using HealthTrackApp.Models;
using SQLite;
namespace HealthTrackApp.Data
{
    public class HealthTrackDB
    {
        private readonly SQLiteAsyncConnection _database;

        public HealthTrackDB()
        {
            string path = Path.Combine( FileSystem.AppDataDirectory, "HealthTrack.db" );
            _database = new SQLiteAsyncConnection( path );
        }

        public async Task InitialiseAsync()
        {
            await _database.CreateTableAsync<UserProfile>();

            System.Diagnostics.Debug.WriteLine(
                "Database created: " + _database.DatabasePath);
        }
        public async Task<UserProfile?> GetProfileAsync()
        {
            await InitialiseAsync();

            return await _database.Table<UserProfile>()
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveProfileAsync(UserProfile user)
        {
            await InitialiseAsync();

            if (user.Id == 0)
            {
                return await _database.InsertAsync(user);
            }

            return await _database.UpdateAsync(user);
        }
    }
}
