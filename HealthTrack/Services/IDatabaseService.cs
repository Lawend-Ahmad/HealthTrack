using System.Threading.Tasks;
using System.Collections.Generic;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    /// <summary>
    /// Defines the contract for all database operations in HealthTrack.
    /// </summary>
    public interface IDatabaseService
    {
        // HealthMeasurement
        Task<List<HealthMeasurement>> GetMeasurementListAsync();
        Task SaveMeasurementAsync(HealthMeasurement measurement);
        Task DeleteMeasurementAsync(HealthMeasurement measurement);

        // Activity
        Task<List<Activity>> GetActivityListAsync();
        Task SaveActivityAsync(Activity activity);
        Task DeleteActivityAsync(Activity activity);

        // Goal
        Task<List<Goal>> GetGoalListAsync();
        Task SaveGoalAsync(Goal goal);
        Task DeleteGoalAsync(Goal goal);

        // UserProfile
        Task<UserProfile?> GetUserProfileAsync();
        Task SaveUserProfileAsync(UserProfile profile);

    }
}
