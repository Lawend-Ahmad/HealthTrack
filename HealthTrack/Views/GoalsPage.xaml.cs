// Author: Lawend Ahmad
// Student ID: L00213685
using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class GoalsPage : ContentPage
{
    public GoalsPage(GoalsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is GoalsViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}
