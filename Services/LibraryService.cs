using System;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    /// <summary>
    /// Service Layer: LibraryService
    /// In an MVVM application, different views and ViewModels must coordinate on the same state.
    /// If AddBookViewModel created its own 'new Library()', and SearchViewModel created its own 'new Library()',
    /// they would have completely separate lists in memory!
    ///
    /// LibraryService uses the Singleton pattern to provide a SINGLE shared instance of the 'Library'
    /// data structure to all ViewModels, ensuring synchronized state across the entire application.
    /// </summary>
    public class LibraryService
    {
        // Singleton pattern: A single static reference to our service.
        private static LibraryService _instance;

        // Thread safety lock (standard practice)
        private static readonly object _lock = new object();

        // The core library model instance
        private readonly Library _library;

        /// <summary>
        /// Public read-only property to access the Library model instance.
        /// </summary>
        public Library Library => _library;

        /// <summary>
        /// Public constructor for Dependency Injection container setup.
        /// </summary>
        public LibraryService()
        {
            _library = new Library();
        }

        /// <summary>
        /// Static property to get the single global instance of LibraryService.
        /// </summary>
        public static LibraryService Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new LibraryService();
                    }
                    return _instance;
                }
            }
        }
    }
}
