using SQLite;
namespace HealthTrackApp.Models
{
    public class Activity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ActivityTypeId { get; set; }

        public double DurationMinutes { get; set; }

        public double CaloriesBurned { get; set; }

        public DateTime RecordedAt { get; set; }

    }
}
