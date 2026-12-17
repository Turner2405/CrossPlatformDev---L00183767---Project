using HealthTrackApp.Data;
using HealthTrackApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Services
{
    public class HealthDataService
    {
        private readonly HealthTrackDB db = new();

        public async Task<List<MeasurementType>> GetMeasurementTypesAsync()
        {
            return await db.GetMeasurementTypesAsync();

        }
        public async Task<List<ActivityType>> GetActivityTypesAsync()
        {
            return await db.GetActivityTypesAsync();
        }
        public async Task<List<Activity>> GetActivitiesAsync()
        {
            var profile = await db.GetProfileAsync();

            if (profile == null)
            {
                return new List<Activity>();
            }

            return await db.GetActivitiesAsync(profile.Id);
        }
        public async Task<List<Goal>> GetGoalsAsync()
        {
            var profile = await db.GetProfileAsync();

            if (profile == null)
            {
                return new List<Goal>();
            }

            return await db.GetGoalsAsync(profile.Id);
        }
        public async Task<List<HealthMeasurement>> GetMeasurementsAsync()
        {
            var user = await db.GetProfileAsync();

            if (user == null)
            {
                return new List<HealthMeasurement>();
            }

            return await db.GetMeasurementsAsync(user.Id);
        }
        public async Task<UserProfile?> GetProfileAsync()
        {
            return await db.GetProfileAsync();
        }
        public async Task<int> SaveActivityAsync(int activityTypeId, int durationMinutes, double caloriesBurned, DateTime date)
        {
            if (activityTypeId < 1 || activityTypeId > 10)
            {
                throw new ArgumentException("Invalid activity type.");
            }
            if (durationMinutes <= 0 || caloriesBurned < 0)
            {
                throw new ArgumentException("Please enter valid activity details.");
            }
            var user = await db.GetProfileAsync();
            if (user == null)
            {
                throw new InvalidOperationException("No user profile found.");
            }
            var activity = new Activity
            {
                UserId = user.Id,
                ActivityTypeId = activityTypeId,
                DurationMinutes = durationMinutes,
                CaloriesBurned = caloriesBurned,
                RecordedAt = date
            };
            return await db.SaveActivityAsync(activity);
        }
        public async Task<int> SaveMeasurementAsync(int measurementTypeId, double value, DateTime date)
        {
            if (!double.IsFinite(value) || value < 0)
            {
                throw new ArgumentException("Please enter a valid measurement.");
            }

            if (measurementTypeId < 1 || measurementTypeId > 6)
            {
                throw new ArgumentException("Invalid measurement type.");
            }

            var user = await db.GetProfileAsync();

            if (user == null)
            {
                throw new InvalidOperationException("No user profile found.");
            }

            var measurement = new HealthMeasurement
            {
                UserId = user.Id,
                MeasurementTypeId = measurementTypeId,
                Value = value,
                RecordedAt = date
            };

            return await db.SaveMeasurementAsync(measurement);
        }
        public async Task<int> SaveGoalAsync(Goal goal)
        { 
            if (goal.TargetValue <= 0 || !double.IsFinite(goal.TargetValue))
            {
                throw new ArgumentException("Please enter a valid target value.");
            }
            var user = await db.GetProfileAsync();
            if(user == null)
            {
                throw new InvalidOperationException("No user profile found.");
            }
            goal.UserId = user.Id;
            return await db.SaveGoalAsync(goal);
        }
          
        public async Task<int> DeleteActivityAsync(Activity activity)
        {
            return await db.DeleteActivityAsync(activity);
        }
        public async Task<int> DeleteGoalAsync(Goal goal)
        {
            return await db.DeleteGoalAsync(goal);
        }
    }
}
