using System;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Commands;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// MainViewModel acts as the "Navigation Controller" or "Shell View Model".
    /// It manages the current active view (via CurrentViewModel) and application-wide states
    /// such as whether the user is logged in.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        // Encapsulation: Private backing fields
        private BaseViewModel _currentViewModel;
        private bool _isLoggedIn;
        private string _currentUserName;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Property representing the active View Model.
        /// Bound to a ContentControl in MainWindow.xaml.
        /// WPF uses DataTemplates in App.xaml to automatically select the matching view.
        /// </summary>
        public BaseViewModel CurrentViewModel
        {
            get { return _currentViewModel; }
            set { SetProperty(ref _currentViewModel, value); }
        }

        /// <summary>
        /// Controls whether the main navigation menu is visible.
        /// The sidebar is collapsed when on the Login screen, and shown on other screens.
        /// </summary>
        public bool IsLoggedIn
        {
            get { return _isLoggedIn; }
            set { SetProperty(ref _isLoggedIn, value); }
        }

        public string CurrentUserName
        {
            get { return _currentUserName; }
            set { SetProperty(ref _currentUserName, value); }
        }

        // Navigation Commands
        public ICommand GoToDashboardCommand { get; }
        public ICommand GoToAddBookCommand { get; }
        public ICommand GoToSearchCommand { get; }
        public ICommand GoToBorrowCommand { get; }
        public ICommand GoToReturnCommand { get; }
        public ICommand GoToViewAllBooksCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            // Set up navigation commands using RelayCommand
            GoToDashboardCommand = new RelayCommand(obj => NavigateToDashboard(CurrentUserName), obj => IsLoggedIn);
            GoToAddBookCommand = new RelayCommand(obj => NavigateToAddBook(), obj => IsLoggedIn);
            GoToSearchCommand = new RelayCommand(obj => NavigateToSearch(), obj => IsLoggedIn);
            GoToBorrowCommand = new RelayCommand(obj => NavigateToBorrow(), obj => IsLoggedIn);
            GoToReturnCommand = new RelayCommand(obj => NavigateToReturn(), obj => IsLoggedIn);
            GoToViewAllBooksCommand = new RelayCommand(obj => NavigateToViewAll(), obj => IsLoggedIn);
            LogoutCommand = new RelayCommand(obj => ExecuteLogout(), obj => IsLoggedIn);

            // Start on the login screen
            ExecuteLogout();
        }

        // Navigation Helper Methods
        public void NavigateToDashboard(string userName)
        {
            IsLoggedIn = true;
            CurrentUserName = userName;
            CurrentViewModel = ActivatorUtilities.CreateInstance<DashboardViewModel>(_serviceProvider, userName);
        }

        private void NavigateToAddBook()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<AddBookViewModel>();
        }

        private void NavigateToSearch()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<SearchViewModel>();
        }

        private void NavigateToBorrow()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<BorrowViewModel>();
        }

        private void NavigateToReturn()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<ReturnViewModel>();
        }

        private void NavigateToViewAll()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<ViewAllBooksViewModel>();
        }

        private void ExecuteLogout()
        {
            IsLoggedIn = false;
            CurrentUserName = string.Empty;
            CurrentViewModel = ActivatorUtilities.CreateInstance<LoginViewModel>(_serviceProvider, this);
        }
    }
}
