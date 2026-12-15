using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using Xamarin.Google.Crypto.Tink.Signature;
namespace HealthTrackApp.Models
{
    public class Goal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int MeasurementTypeId { get; set; }

        public double TargetValue { get; set; }

        public GoalPeriod Period { get; set; }

    }
}
