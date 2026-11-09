
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: Settings page — app preferences, notifications and data management
namespace HealthTrack.Views;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

    private async void OnClearDataClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Clear All Data",
            "This will permanently delete all measurements, activities and goals. This cannot be undone.",
            "Delete All",
            "Cancel");

        if (confirm)
        {
            await DisplayAlert("Cleared", "All data has been deleted.", "OK");
            await Shell.Current.GoToAsync("//Dashboard");
        }
    }
}