using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Models
{
    public class MeasurementType
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UnitId { get; set; }
    }
}
