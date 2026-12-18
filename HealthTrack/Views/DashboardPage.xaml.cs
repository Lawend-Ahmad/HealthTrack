// Author: Lawend Ahmad
// Student ID: L00213685
using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DashboardViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}
