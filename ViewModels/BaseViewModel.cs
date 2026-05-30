using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// MVVM & Data Binding Requirement: INotifyPropertyChanged Base
    /// This is the base class for all ViewModels. It implements INotifyPropertyChanged.
    ///
    /// In WPF, when a property in C# changes (e.g., BookName = "New Title"), the UI does NOT 
    /// know it should refresh itself unless the class raises the PropertyChanged event.
    /// By inheriting from BaseViewModel, all our child ViewModels get this capability for free.
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when a property value changes. WPF listens to this event.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event.
        /// [CallerMemberName] is a cool C# feature that automatically fills in the 
        /// propertyName argument with the name of the calling property, so we don't have to hardcode it!
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// A helper method to easily set a property's value and trigger PropertyChanged 
        /// ONLY if the value has actually changed. This avoids unnecessary UI updates.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="storage">Reference to the private backing field.</param>
        /// <param name="value">The new value being set.</param>
        /// <param name="propertyName">The property name (automatically filled by compiler).</param>
        /// <returns>True if the value changed and notification was sent; otherwise false.</returns>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            // If the value hasn't changed, do nothing.
            if (Equals(storage, value))
                return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
