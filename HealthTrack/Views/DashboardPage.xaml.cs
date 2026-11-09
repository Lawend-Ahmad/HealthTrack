// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Dashboard page - main screen shown when the app starts
namespace HealthTrack.Views;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();
	}

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("UserProfile");
    }

}