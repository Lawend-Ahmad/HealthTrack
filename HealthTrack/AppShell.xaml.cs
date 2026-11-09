
// Author: Lawend Ahmad
// Student ID: L00213685
// Date: 23/10/2026
// Description: AppShell — defines the application's navigation structure
namespace HealthTrack
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("UserProfile", typeof(Views.UserProfilePage));
            Routing.RegisterRoute("Settings", typeof(Views.SettingsPage));
        }
    }
}
