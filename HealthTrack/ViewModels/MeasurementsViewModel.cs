using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class MeasurementsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<HealthMeasurement> Measurements { get; } = new();

        [ObservableProperty] private string _type = string.Empty;
        [ObservableProperty] private double _value;
        [ObservableProperty] private string _unit = string.Empty;
        [ObservableProperty] private string _notes = string.Empty;

        public MeasurementsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Measurements";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;
            var items = await _databaseService.GetMeasurementListAsync();
            Measurements.Clear();
            foreach (var item in items)
                Measurements.Add(item);
            IsBusy = false;
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Type)) return;
            var measurement = new HealthMeasurement
            {
                Type = Type,
                Value = Value,
                Unit = Unit,
                Notes = Notes
            };
            await _databaseService.SaveMeasurementAsync(measurement);
            Measurements.Add(measurement);
            Type = string.Empty; Value = 0; Unit = string.Empty; Notes = string.Empty;
        }

        [RelayCommand]
        async Task DeleteAsync(HealthMeasurement measurement)
        {
            await _databaseService.DeleteMeasurementAsync(measurement);
            Measurements.Remove(measurement);
        }
    }
}