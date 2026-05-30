using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// OOP Principle: INHERITANCE (Derived Class)
    /// The User class inherits from the Person base class.
    /// This means User automatically gains access to all public properties and methods of Person (like FullName),
    /// while adding its own specialized properties (Username, Password).
    /// </summary>
    public class User : Person
    {
        // Encapsulation: Private backing fields
        private string _username;
        private string _password;

        /// <summary>
        /// Public property exposing username with validation.
        /// </summary>
        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim();
            }
        }

        /// <summary>
        /// Public property exposing password.
        /// </summary>
        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                    throw new ArgumentException("Password must be at least 4 characters long.");
                _password = value;
            }
        }

        /// <summary>
        /// Constructor for the User class.
        /// It calls the base class constructor of Person using the ': base(fullName)' syntax.
        /// </summary>
        public User(string fullName, string username, string password) : base(fullName)
        {
            Username = username;
            Password = password;
        }

        /// <summary>
        /// Simple helper method to validate login credentials.
        /// </summary>
        public bool ValidateCredentials(string enteredUsername, string enteredPassword)
        {
            return Username.Equals(enteredUsername, StringComparison.OrdinalIgnoreCase) && Password == enteredPassword;
        }
    }
}
