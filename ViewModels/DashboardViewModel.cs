using System;
using System.Linq;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// DashboardViewModel represents the landing page after a user logs in.
    /// It displays a welcome message and summary stats of the library.
    /// </summary>
    public class DashboardViewModel : BaseViewModel
    {
        private string _welcomeMessage;
        private int _totalBooksCount;
        private int _totalQuantityCount;
        private int _distinctCategoriesCount;

        public string WelcomeMessage
        {
            get { return _welcomeMessage; }
            set { SetProperty(ref _welcomeMessage, value); }
        }

        public int TotalBooksCount
        {
            get { return _totalBooksCount; }
            set { SetProperty(ref _totalBooksCount, value); }
        }

        public int TotalQuantityCount
        {
            get { return _totalQuantityCount; }
            set { SetProperty(ref _totalQuantityCount, value); }
        }

        public int DistinctCategoriesCount
        {
            get { return _distinctCategoriesCount; }
            set { SetProperty(ref _distinctCategoriesCount, value); }
        }

        private readonly LibraryService _libraryService;

        public DashboardViewModel(LibraryService libraryService, string userFullName)
        {
            _libraryService = libraryService;
            WelcomeMessage = $"Welcome back, {userFullName}!";
            RefreshStats();
        }

        /// <summary>
        /// Retrieves the latest state from the injected LibraryService to update stats.
        /// </summary>
        public void RefreshStats()
        {
            var library = _libraryService.Library;
            TotalBooksCount = library.Books.Count;
            TotalQuantityCount = library.Books.Sum(b => b.Quantity);
            DistinctCategoriesCount = library.Books.Select(b => b.Category).Distinct().Count();
        }
    }
}
