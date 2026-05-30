using System;
using System.Linq;
using System.Windows.Input;
using LibraryManagementSystem.Commands;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// LoginViewModel handles the data binding and commands for the LoginView.
    /// It demonstrates properties, validation, and command binding.
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        // Encapsulation: Private backing fields
        private string _username;
        private string _password;
        private string _errorMessage;
        private readonly MainViewModel _mainViewModel;
        private readonly LibraryService _libraryService;

        // Public properties that the UI binds to (TwoWay Binding)
        public string Username
        {
            get { return _username; }
            set { SetProperty(ref _username, value); }
        }

        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }

        // Public property showing error message to user (OneWay Binding)
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { SetProperty(ref _errorMessage, value); }
        }

        // Command Binding: Triggered when the Login button is clicked
        public ICommand LoginCommand { get; }

        /// <summary>
        /// Constructor receives the MainViewModel and LibraryService via Dependency Injection.
        /// </summary>
        public LoginViewModel(MainViewModel mainViewModel, LibraryService libraryService)
        {
            _mainViewModel = mainViewModel;
            _libraryService = libraryService;
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        /// <summary>
        /// Method that runs when the user clicks the Login button.
        /// </summary>
        private void ExecuteLogin(object obj)
        {
            // Simple check: Is the fields empty?
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter both Username and Password.";
                return;
            }

            // Retrieve the seeded users list from our shared LibraryService
            var library = _libraryService.Library;
            var user = library.Users.FirstOrDefault(u => u.ValidateCredentials(Username, Password));

            if (user != null)
            {
                // Login Success: Navigate to the Dashboard View!
                ErrorMessage = string.Empty;
                _mainViewModel.NavigateToDashboard(user.FullName);
            }
            else
            {
                // Login Failure
                ErrorMessage = "Invalid Username or Password. Try 'admin' / 'admin123'!";
            }
        }
    }
}
