// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: HealthMeasurement.cs — Model class representing a single health measurement record
using SQLite;

namespace HealthTrack.Models
{
    [Table("HealthMeasurements")]
    public class HealthMeasurement
    { 
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
        public double Value { get; set; }
        [MaxLength(50)]
        public string Unit { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; } = DateTime.Now;
        [MaxLength(400)]
        public string Notes { get; set; } = string.Empty;
    }
}
