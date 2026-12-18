using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        [ObservableProperty] private string _userName = "User";
        [ObservableProperty] private double _bmi;
        [ObservableProperty] private int _activitiesThisWeek;
        [ObservableProperty] private int _activeGoals;
        [ObservableProperty] private string _lastMeasurement = "No data yet";

        public DashboardViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Dashboard";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;

            var profile = await _databaseService.GetUserProfileAsync();
            if (profile != null)
            {
                UserName = profile.Name;
                Bmi = profile.BMI;
            }

            var activities = await _databaseService.GetActivityListAsync();
            var weekAgo = DateTime.Now.AddDays(-7);
            ActivitiesThisWeek = activities.Count(a => a.RecordedAt >= weekAgo);

            var goals = await _databaseService.GetGoalListAsync();
            ActiveGoals = goals.Count(g => g.Status == "Active");

            var measurements = await _databaseService.GetMeasurementListAsync();
            var last = measurements.OrderByDescending(m => m.RecordedAt).FirstOrDefault();
            if (last != null)
                LastMeasurement = $"{last.Type}: {last.Value} {last.Unit}";

            IsBusy = false;
        }
    }
}
