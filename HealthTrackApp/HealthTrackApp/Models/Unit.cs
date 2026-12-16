using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
namespace HealthTrackApp.Models
{
   public class Unit
    {
        [PrimaryKey]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Name { get; set; }

        [Unique, NotNull]
        public string Symbol { get; set; } = string.Empty;
    }
}
