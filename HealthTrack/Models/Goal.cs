// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Goal.cs — Model class representing a single goal record
using SQLite;

namespace HealthTrack.Models
{
    [Table("Goals")]
    public class Goal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(30)]
        public string Category { get; set; } = string.Empty;
        public double StartValue { get; set; }
        [MaxLength(400)]
        public string Notes { get; set; } = string.Empty;
        public double CurrentValue { get; set; }
        public double TargetValue { get; set; }
        [MaxLength(20)]
        public string Unit { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime TargetDate { get; set; }
        [MaxLength(20)]
        public string Status { get; set; } = "Active"; // Possible values: Active, Completed, Paused
        [Ignore]
        public double ProgressPercent =>
            StartValue == TargetValue ? 100 :
            Math.Clamp(
                (CurrentValue - StartValue) /
                (TargetValue - StartValue) * 100,
                0, 100
            );
    }

}
