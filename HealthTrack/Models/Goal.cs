// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Goal.cs — Model class representing a single goal record
namespace HealthTrack.Models
{
    public class Goal
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double StartValue { get; set; }
        public string Notes { get; set; } = string.Empty;
        public double CurrentValue { get; set; }
        public double TargetValue { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime TargetDate { get; set; }
        public string Status { get; set; } = "Active"; // Possible values: Active, Completed, Paused
        public double ProgressPercent =>
            StartValue == TargetValue ? 100 :
            Math.Clamp(
                (CurrentValue - StartValue) /
                (TargetValue - StartValue) * 100,
                0, 100
            );
    }

}
