using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace HealthTrackApp.Models
{
    public class ActivityType
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ActivityCategory Category { get; set; }
    }
}
