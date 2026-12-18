using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class ActivityViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<Activity> Activities { get; } = new();

        [ObservableProperty] private string _type = string.Empty;
        [ObservableProperty] private int _duration;
        [ObservableProperty] private string _intensity = string.Empty;
        [ObservableProperty] private string _notes = string.Empty;

        public ActivityViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Activity";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;
            var items = await _databaseService.GetActivityListAsync();
            Activities.Clear();
            foreach (var item in items)
                Activities.Add(item);
            IsBusy = false;
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Type)) return;
            var activity = new Activity
            {
                Type = Type,
                Duration = Duration,
                Intensity = Intensity,
                Notes = Notes
            };
            await _databaseService.SaveActivityAsync(activity);
            Activities.Add(activity);
            Type = string.Empty; Duration = 0; Intensity = string.Empty; Notes = string.Empty;
        }

        [RelayCommand]
        async Task DeleteAsync(Activity activity)
        {
            await _databaseService.DeleteActivityAsync(activity);
            Activities.Remove(activity);
        }
    }
}
