// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: UserProfile.cs — Model class representing a user profile
using SQLite;

namespace HealthTrack.Models
{
    [Table("UserProfiles")]
    public class UserProfile
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        [MaxLength(10)]
        public string Gender { get; set; } = string.Empty;
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        [MaxLength(20)]
        public string ActivityLevel { get; set; } = string.Empty;
        [MaxLength(30)]
        public string WeightUnit { get; set; } = "kg"; // Default to kilograms
        [MaxLength(30)]
        public string DistanceUnit { get; set; } = "km"; // Default to kilometers
        [Ignore]
        public double BMI => HeightCm > 0 ? WeightKg / ((HeightCm / 100) * (HeightCm / 100)): 0;
    }
}
