using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class GoalsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<Goal> Goals { get; } = new();

        [ObservableProperty] private string _title = string.Empty;
        [ObservableProperty] private string _category = string.Empty;
        [ObservableProperty] private double _targetValue;
        [ObservableProperty] private double _startValue;
        [ObservableProperty] private string _unit = string.Empty;
        [ObservableProperty] private string _notes = string.Empty;

        public GoalsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Goals";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;
            var items = await _databaseService.GetGoalListAsync();
            Goals.Clear();
            foreach (var item in items)
                Goals.Add(item);
            IsBusy = false;
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Title)) return;
            var goal = new Goal
            {
                Title = Title,
                Category = Category,
                StartValue = StartValue,
                CurrentValue = StartValue,
                TargetValue = TargetValue,
                Unit = Unit,
                Notes = Notes,
                TargetDate = DateTime.Now.AddMonths(1)
            };
            await _databaseService.SaveGoalAsync(goal);
            Goals.Add(goal);
            Title = string.Empty; Category = string.Empty;
            TargetValue = 0; StartValue = 0; Unit = string.Empty; Notes = string.Empty;
        }

        [RelayCommand]
        async Task DeleteAsync(Goal goal)
        {
            await _databaseService.DeleteGoalAsync(goal);
            Goals.Remove(goal);
        }
    }
}
