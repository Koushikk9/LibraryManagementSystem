using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagementSystem.Commands;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// SearchViewModel handles the user inputs for searching books.
    /// It demonstrates using ObservableCollection to bind dynamically to the DataGrid.
    /// </summary>
    public class SearchViewModel : BaseViewModel
    {
        private string _searchQuery;
        private string _selectedCategory;
        private ObservableCollection<string> _categories;
        private ObservableCollection<Book> _searchResults;

        // Two-way bindings for input controls
        public string SearchQuery
        {
            get { return _searchQuery; }
            set { SetProperty(ref _searchQuery, value); }
        }

        public string SelectedCategory
        {
            get { return _selectedCategory; }
            set { SetProperty(ref _selectedCategory, value); }
        }

        // Collection Binding: ItemsSource for the Category ComboBox selector
        public ObservableCollection<string> Categories
        {
            get { return _categories; }
            set { SetProperty(ref _categories, value); }
        }

        // Collection Binding: ItemsSource for the Search Results DataGrid
        // Collections Requirement: We use ObservableCollection so the DataGrid in XAML 
        // automatically adds, removes, or updates rows in real-time when the collection changes.
        public ObservableCollection<Book> SearchResults
        {
            get { return _searchResults; }
            set { SetProperty(ref _searchResults, value); }
        }

        public ICommand SearchCommand { get; }

        private readonly LibraryService _libraryService;

        public SearchViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;
            SearchCommand = new RelayCommand(ExecuteSearch);
            SearchResults = new ObservableCollection<Book>();
            Categories = new ObservableCollection<string>();

            LoadCategories();
            ExecuteSearch(null); // Run empty search initially to show all books
        }

        /// <summary>
        /// Populates list of distinct categories for filtering.
        /// </summary>
        private void LoadCategories()
        {
            Categories.Clear();
            Categories.Add("All Categories");

            var library = _libraryService.Library;
            var distinctCategories = library.Books.Select(b => b.Category).Distinct();

            foreach (var cat in distinctCategories)
            {
                Categories.Add(cat);
            }

            SelectedCategory = "All Categories";
        }

        /// <summary>
        /// Executed when the user clicks the "Search" button.
        /// </summary>
        private void ExecuteSearch(object obj)
        {
            var library = _libraryService.Library;

            // OOP Principle: POLYMORPHISM (Method Overloading in action!)
            // We call different search methods depending on the filter selections.
            System.Collections.Generic.List<Book> results;

            if (SelectedCategory == "All Categories")
            {
                // Method Overloading: Calls SearchBooks(string query)
                results = library.SearchBooks(SearchQuery);
            }
            else
            {
                // Method Overloading: Calls SearchBooks(string query, string category)
                results = library.SearchBooks(SearchQuery, SelectedCategory);
            }

            // Sync findings to our ObservableCollection which is bound to the DataGrid.
            SearchResults.Clear();
            foreach (var book in results)
            {
                SearchResults.Add(book);
            }
        }
    }
}
