using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class TrendsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<HealthMeasurement> RecentMeasurements { get; } = new();

        [ObservableProperty] private string _selectedType = "Body Weight";

        public TrendsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Trends";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;
            var items = await _databaseService.GetMeasurementListAsync();
            RecentMeasurements.Clear();
            foreach (var item in items
                .Where(m => m.Type == SelectedType)
                .OrderByDescending(m => m.RecordedAt)
                .Take(10))
            {
                RecentMeasurements.Add(item);
            }
            IsBusy = false;
        }
    }
}
