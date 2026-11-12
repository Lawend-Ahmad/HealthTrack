using Microsoft.Extensions.Logging;
using HealthTrack.Services;
using HealthTrack.ViewModels;
using HealthTrack.Views;

namespace HealthTrack
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();

#endif

            // Services
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();

            // ViewModels
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<MeasurementsViewModel>();
            builder.Services.AddTransient<ActivityViewModel>();
            builder.Services.AddTransient<GoalsViewModel>();
            builder.Services.AddTransient<UserProfileViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<TrendsViewModel>();

            // Pages
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<MeasurementsPage>();
            builder.Services.AddTransient<ActivityPage>();
            builder.Services.AddTransient<GoalsPage>();
            builder.Services.AddTransient<UserProfilePage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<TrendsPage>();

            return builder.Build();
        }
    }
}
