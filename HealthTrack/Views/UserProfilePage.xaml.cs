// Author: Lawend Ahmad
// Student ID: L00213685
using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class UserProfilePage : ContentPage
{
    public UserProfilePage(UserProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is UserProfileViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Settings");
    }
}
