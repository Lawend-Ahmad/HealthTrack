using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrack.Models;
using HealthTrack.Services;

namespace HealthTrack.ViewModels
{
    public partial class UserProfileViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        [ObservableProperty] private string _name = string.Empty;
        [ObservableProperty] private double _heightCm;
        [ObservableProperty] private double _weightKg;
        [ObservableProperty] private string _gender = string.Empty;
        [ObservableProperty] private string _activityLevel = string.Empty;
        [ObservableProperty] private DateTime _dateOfBirth = DateTime.Now.AddYears(-25);
        [ObservableProperty] private double _bmi;

        public UserProfileViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Profile";
        }

        [RelayCommand]
        async Task LoadAsync()
        {
            IsBusy = true;
            var profile = await _databaseService.GetUserProfileAsync();
            if (profile != null)
            {
                Name = profile.Name;
                HeightCm = profile.HeightCm;
                WeightKg = profile.WeightKg;
                Gender = profile.Gender;
                ActivityLevel = profile.ActivityLevel;
                DateOfBirth = profile.DateOfBirth;
                Bmi = profile.BMI;
            }
            IsBusy = false;
        }

        [RelayCommand]
        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var profile = new UserProfile
            {
                Name = Name,
                HeightCm = HeightCm,
                WeightKg = WeightKg,
                Gender = Gender,
                ActivityLevel = ActivityLevel,
                DateOfBirth = DateOfBirth
            };
            await _databaseService.SaveUserProfileAsync(profile);
            Bmi = profile.BMI;
        }
    }
}
