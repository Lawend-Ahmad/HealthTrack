// Author: Lawend Ahmad
// Student ID: L00213685
using HealthTrack.ViewModels;

namespace HealthTrack.Views;

public partial class TrendsPage : ContentPage
{
    public TrendsPage(TrendsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TrendsViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}
