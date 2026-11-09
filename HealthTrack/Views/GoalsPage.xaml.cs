
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Goals page — create and track personal health goals
namespace HealthTrack.Views;

public partial class GoalsPage : ContentPage
{
	public GoalsPage()
	{
		InitializeComponent();
	}

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Add Goal", "Goal form coming soon.", "OK");
    }
}