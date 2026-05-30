using System;
using System.Collections.ObjectModel;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// ViewAllBooksViewModel displays the entire catalog.
    /// It populates an ObservableCollection with all books currently in the LibraryService.
    /// </summary>
    public class ViewAllBooksViewModel : BaseViewModel
    {
        private ObservableCollection<Book> _books;

        // Collection Binding: ItemsSource for the main catalog DataGrid
        public ObservableCollection<Book> Books
        {
            get { return _books; }
            set { SetProperty(ref _books, value); }
        }

        private readonly LibraryService _libraryService;

        public ViewAllBooksViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;
            // Pull the latest books from our central LibraryService
            var library = _libraryService.Library;
            
            // Instantiate our ObservableCollection using the List of Books.
            // When we view this page, it will always show the most up-to-date book collection.
            Books = new ObservableCollection<Book>(library.Books);
        }
    }
}
