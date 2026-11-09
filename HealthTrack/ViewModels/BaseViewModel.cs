using CommunityToolkit.Mvvm.ComponentModel;

namespace HealthTrack.ViewModels
{
    /// <summary>
    /// Represents the base view model class that provides common functionality for all view models in the application.  
    /// </summary>
    public abstract partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        /// <summary>
        /// Gets or sets a value indicating whether the view model is busy.
        /// </summary>
        private bool isBusy;
        [ObservableProperty]
        /// <summary>
        /// Gets or sets the title of the view model.
        /// </summary>
        private string title = string.Empty;
        /// <summary>
        /// Gets a value indicating whether the view model is not busy.
        /// </summary>
        public bool IsNotBusy => !IsBusy;
    }
}
