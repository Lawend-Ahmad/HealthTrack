using SQLite;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection _database;
        public DatabaseService()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "healthtrack.db");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<HealthMeasurement>().Wait();
            _database.CreateTableAsync<Activity>().Wait();
            _database.CreateTableAsync<Goal>().Wait();
            _database.CreateTableAsync<UserProfile>().Wait();
        }

        public Task<List<HealthMeasurement>> GetMeasurementListAsync()
        {
            return _database.Table<HealthMeasurement>().ToListAsync();
        }

        public Task SaveMeasurementAsync(HealthMeasurement measurement)
        {
            return measurement.Id == 0
                ? _database.InsertAsync(measurement)
                : _database.UpdateAsync(measurement);
        }

        public Task DeleteMeasurementAsync(HealthMeasurement measurement)
        {
            return _database.DeleteAsync(measurement);
        }

        // Activity
        public Task<List<Activity>> GetActivityListAsync()
        {
            return _database.Table<Activity>().ToListAsync();
        }

        public Task SaveActivityAsync(Activity activity)
        {
            return activity.Id == 0
                ? _database.InsertAsync(activity)
                : _database.UpdateAsync(activity);
        }

        public Task DeleteActivityAsync(Activity activity)
        {
            return _database.DeleteAsync(activity);
        }

        // Goal
        public Task<List<Goal>> GetGoalListAsync()
        {
            return _database.Table<Goal>().ToListAsync();
        }

        public Task SaveGoalAsync(Goal goal)
        {
            return goal.Id == 0
                ? _database.InsertAsync(goal)
                : _database.UpdateAsync(goal);
        }

        public Task DeleteGoalAsync(Goal goal)
        {
            return _database.DeleteAsync(goal);
        }

        // UserProfile
        public Task<UserProfile?> GetUserProfileAsync()
        {
            return _database.Table<UserProfile>().FirstOrDefaultAsync()!;
        }

        public Task SaveUserProfileAsync(UserProfile userProfile)
        {
            return userProfile.Id == 0
                ? _database.InsertAsync(userProfile)
                : _database.UpdateAsync(userProfile);
        }
    }
}
