// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: UserProfile.cs — Model class representing a user profile
namespace HealthTrack.Models
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public string ActivityLevel { get; set; } = string.Empty;
        public string WeightUnit { get; set; } = "kg"; // Default to kilograms
        public string DistanceUnit { get; set; } = "km"; // Default to kilometers
        public double BMI => HeightCm > 0 ? WeightKg / ((HeightCm / 100) * (HeightCm / 100)): 0;
    }
}
