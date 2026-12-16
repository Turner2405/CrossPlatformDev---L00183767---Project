using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace HealthTrackApp.Models
{
    public class HealthMeasurement
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MeasurementTypeId { get; set; }
        public double Value { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}
