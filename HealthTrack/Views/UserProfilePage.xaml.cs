
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: User Profile page — view and edit user profile information
namespace HealthTrack.Views;

public partial class UserProfilePage : ContentPage
{
	public UserProfilePage()
	{
		InitializeComponent();
	}

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Settings");
    }
}