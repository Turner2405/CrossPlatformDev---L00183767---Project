using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
namespace HealthTrackApp.Models
{
   public class Unit
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
    }
}
