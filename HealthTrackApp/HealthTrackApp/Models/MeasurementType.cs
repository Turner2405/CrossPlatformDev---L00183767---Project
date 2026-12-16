using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.Models
{
    public class MeasurementType
    {
        [PrimaryKey]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Name { get; set; } = string.Empty;

        [NotNull]
        public int UnitId { get; set; }
    }
}
