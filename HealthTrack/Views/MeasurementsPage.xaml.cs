// Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Measurements page - displays user's health measurements
namespace HealthTrack.Views;

public partial class MeasurementsPage : ContentPage
{
	public MeasurementsPage()
	{
		InitializeComponent();
	}

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Add Measurement", "Measurement form coming soon.", "OK");
    }
}