// Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Measurements page - displays user's health measurements
using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class MeasurementsPage : ContentPage
{
    public MeasurementsPage(MeasurementsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MeasurementsViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}
