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
            await _database.ExecuteAsync("PRAGMA foreign_keys=ON");

            await _database.CreateTableAsync<UserProfile>();
            await _database.CreateTableAsync<Unit>();
            await _database.CreateTableAsync<ActivityType>();

            await CreateRelationalTablesAsync();
            await SeedDataAsync();
        }
        private async Task CreateRelationalTablesAsync()
        {
            await _database.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS MeasurementType (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL UNIQUE,
                UnitId INTEGER NOT NULL REFERENCES Unit(Id)
            )");
            await _database.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS HealthMeasurement (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL REFERENCES UserProfile(Id),
                MeasurementTypeId INTEGER NOT NULL REFERENCES MeasurementType(Id),
                Value REAL NOT NULL,
                RecordedAt INTEGER NOT NULL,
                UNIQUE (UserId, MeasurementTypeId, RecordedAt)
            )");
            await _database.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS Activity (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL REFERENCES UserProfile(Id),
                ActivityTypeId INTEGER NOT NULL REFERENCES ActivityType(Id),
                DurationMinutes INTEGER NOT NULL,
                CaloriesBurned REAL NOT NULL,
                RecordedAt INTEGER NOT NULL
                
            )");
            await _database.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS Goal (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL REFERENCES UserProfile(Id),
                MeasurementTypeId INTEGER NOT NULL REFERENCES MeasurementType(Id),
                TargetValue REAL NOT NULL,
                Period INTEGER NOT NULL,
                UNIQUE (UserId, MeasurementTypeId, Period))");
        }
        private async Task SeedDataAsync()
        {
            var units = new List<Unit>
            {
                new Unit { Id = 1, Name = "Kilogram", Symbol = "kg" },
                new Unit { Id = 2, Name = "Centimetre", Symbol = "cm" },
                new Unit { Id = 3, Name = "Steps", Symbol = "steps" },
                new Unit { Id = 4, Name = "Beats per minute", Symbol = "BPM" },
                new Unit { Id = 5, Name = "Hour", Symbol = "h" },
                new Unit { Id = 6, Name = "Millilitre", Symbol = "ml" },
                new Unit { Id = 7, Name = "Minute", Symbol = "min" },
                new Unit { Id = 8, Name = "Kilocalorie", Symbol = "kcal" }
            };

            foreach (var unit in units)
            {
                await _database.InsertAsync(unit, "OR IGNORE");
            }


            var measurementTypes = new List<MeasurementType>
            {
                new MeasurementType { Id = 1, Name = "Weight", UnitId = 1 },
                new MeasurementType { Id = 2, Name = "Height", UnitId = 2 },
                new MeasurementType { Id = 3, Name = "Steps", UnitId = 3 },
                new MeasurementType { Id = 4, Name = "Heart Rate", UnitId = 4 },
                new MeasurementType { Id = 5, Name = "Sleep", UnitId = 5 },
                new MeasurementType { Id = 6, Name = "Water Intake", UnitId = 6 },
                new MeasurementType { Id = 7, Name = "Exercise Duration", UnitId = 7 },
                new MeasurementType { Id = 8, Name = "Calories Burned", UnitId = 8 }
            };

            foreach (var measurementType in measurementTypes)
            {
                await _database.InsertAsync(measurementType, "OR IGNORE");
            }


            var activityTypes = new List<ActivityType>
            {
                new ActivityType { Id = 1, Name = "Walking", Category = ActivityCategory.Cardio },
                new ActivityType { Id = 2, Name = "Running", Category = ActivityCategory.Cardio },
                new ActivityType { Id = 3, Name = "Cycling", Category = ActivityCategory.Cardio },
                new ActivityType { Id = 4, Name = "Swimming", Category = ActivityCategory.Cardio },
                new ActivityType { Id = 5, Name = "Weightlifting", Category = ActivityCategory.Strength },
                new ActivityType { Id = 6, Name = "Football", Category = ActivityCategory.Sport },
                new ActivityType { Id = 7, Name = "Basketball", Category = ActivityCategory.Sport },
                new ActivityType { Id = 8, Name = "BJJ", Category = ActivityCategory.Sport },
                new ActivityType { Id = 9, Name = "Yoga", Category = ActivityCategory.Flexibility },
                new ActivityType { Id = 10, Name = "Other", Category = ActivityCategory.Other }
            };

            foreach (var activityType in activityTypes)
            {
                await _database.InsertAsync(activityType, "OR IGNORE");
            }
        }

        public async Task SeedDefaultGoalsAsync(int userId)
        {
            System.Diagnostics.Debug.WriteLine(
                    $"Seeding default goals for user {userId}");
            var goals = new List<Goal>
            {
            new Goal
            {
                UserId = userId,
                MeasurementTypeId = 3,
                TargetValue = 10000,
                Period = GoalPeriod.Daily
            },
            new Goal
            {
                UserId = userId,
                MeasurementTypeId = 5,
                TargetValue = 8,
                Period = GoalPeriod.Daily
            },
            new Goal
            {
                UserId = userId,
                MeasurementTypeId = 6,
                TargetValue = 2000,
                Period = GoalPeriod.Daily
            }
            };
            foreach (var goal in goals)
            {
                int result = await _database.InsertAsync(goal, "OR IGNORE");
                System.Diagnostics.Debug.WriteLine(
                $"Goal type: {goal.MeasurementTypeId}, Rows inserted: {result}");
            }
            System.Diagnostics.Debug.WriteLine("Seeding default goals");
        }
        public async Task<UserProfile?> GetProfileAsync()
        {
            await InitialiseAsync();

            return await _database.Table<UserProfile>()
                .FirstOrDefaultAsync();
        }
        public async Task<List<MeasurementType>> GetMeasurementTypesAsync()
        {
            await InitialiseAsync();
            return await _database.Table<MeasurementType>().ToListAsync();
        }
        public async Task<List<HealthMeasurement>> GetMeasurementsAsync(int userId)
        {
            await InitialiseAsync();
            return await _database.Table<HealthMeasurement>()
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.RecordedAt)
                .ToListAsync();
        }
        public async Task<List<ActivityType>> GetActivityTypesAsync()
        {
            await InitialiseAsync();

            return await _database.Table<ActivityType>()
                .OrderBy(a => a.Name)
                .ToListAsync();
        }
        public async Task<List<Activity>> GetActivitiesAsync(int userId)
        {
            await InitialiseAsync();

            return await _database.Table<Activity>()
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.RecordedAt)
                .ToListAsync();
        }
        public async Task<List<Goal>> GetGoalsAsync(int userId)
        {
            await InitialiseAsync();

            await SeedDefaultGoalsAsync(userId);

            return await _database.Table<Goal>()
                .Where(g => g.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> SaveMeasurementAsync(HealthMeasurement measurement)
        {
            await InitialiseAsync();

            measurement.RecordedAt = measurement.RecordedAt.Date;
            
            var existingMeasurement = await _database.Table<HealthMeasurement>()
                 .Where(m => m.UserId == measurement.UserId &&
                    m.MeasurementTypeId == measurement.MeasurementTypeId &&
                    m.RecordedAt == measurement.RecordedAt)
        .FirstOrDefaultAsync();

            if (existingMeasurement != null)
            {
                measurement.Id = existingMeasurement.Id;
                if(measurement.MeasurementTypeId is 3 or 6)
                {
                    measurement.Value += existingMeasurement.Value;
                }
                return await _database.UpdateAsync(measurement);
            }

            return await _database.InsertAsync(measurement);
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
        public async Task<int> SaveActivityAsync(Activity activity)
        {
            await InitialiseAsync();

            if (activity.Id == 0)
            {
                return await _database.InsertAsync(activity);
            }

            return await _database.UpdateAsync(activity);
        }
        public async Task<int> SaveGoalAsync(Goal goal)
        {
            await InitialiseAsync();
            if (goal.Id == 0)
            {
                return await _database.InsertAsync(goal);
            }
            return await _database.UpdateAsync(goal);
        }
        public async Task<int> DeleteMeasurementAsync(HealthMeasurement measurement)
        {
            await InitialiseAsync();

            return await _database.DeleteAsync(measurement);
        }
        public async Task<int> DeleteActivityAsync(Activity activity)
        {
            await InitialiseAsync();

            return await _database.DeleteAsync(activity);
        }
        public async Task<int> DeleteGoalAsync(Goal goal)
        {
            await InitialiseAsync();

            return await _database.DeleteAsync(goal);
        }
    }
}
