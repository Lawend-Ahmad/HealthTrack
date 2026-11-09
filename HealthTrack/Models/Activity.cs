// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Activity.cs — Model class representing a single exercise or activity record
namespace HealthTrack.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public int Duration { get; set; }
        public double Distance { get; set; }
        public string Intensity { get; set; } = string.Empty;
        public int Sets { get; set; }
        public int Reps { get; set; }
        public double WeightKg { get; set; } // Strength training
        public DateTime RecordedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;
    }
}
