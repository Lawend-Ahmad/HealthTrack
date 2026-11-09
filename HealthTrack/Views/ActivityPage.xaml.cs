
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Activity page — log and review exercise and physical activities
namespace HealthTrack.Views;

public partial class ActivityPage : ContentPage
{
	public ActivityPage()
	{
		InitializeComponent();
	}

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Log Activity", "Activity form coming soon.", "OK");
    }
}