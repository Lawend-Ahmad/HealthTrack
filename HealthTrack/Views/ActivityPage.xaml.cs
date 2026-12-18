
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Activity page — log and review exercise and physical activities

using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class ActivityPage : ContentPage
{
    public ActivityPage(ActivityViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ActivityViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}