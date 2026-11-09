// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: HealthMeasurement.cs — Model class representing a single health measurement record
namespace HealthTrack.Models
{
    public class HealthMeasurement
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public double Value { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;
    }
}
