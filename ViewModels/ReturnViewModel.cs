using System;
using System.Windows.Input;
using LibraryManagementSystem.Commands;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// ReturnViewModel handles returning a book.
    /// It displays dynamic details as the user types, and increases the book quantity in stock.
    /// </summary>
    public class ReturnViewModel : BaseViewModel
    {
        private string _bookId;
        private string _bookDetails;
        private string _statusMessage;
        private bool _isError;

        public string BookId
        {
            get { return _bookId; }
            set
            {
                if (SetProperty(ref _bookId, value))
                {
                    LookupBookDetails();
                }
            }
        }

        public string BookDetails
        {
            get { return _bookDetails; }
            set { SetProperty(ref _bookDetails, value); }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            set { SetProperty(ref _statusMessage, value); }
        }

        public bool IsError
        {
            get { return _isError; }
            set { SetProperty(ref _isError, value); }
        }

        public ICommand ReturnCommand { get; }

        private readonly LibraryService _libraryService;

        public ReturnViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;
            ReturnCommand = new RelayCommand(ExecuteReturn, CanReturn);
        }

        private void LookupBookDetails()
        {
            if (string.IsNullOrWhiteSpace(BookId))
            {
                BookDetails = "Enter a Book ID to view details...";
                return;
            }

            var library = _libraryService.Library;
            Book book = library.SearchBookById(BookId);

            if (book != null)
            {
                // Polymorphic method call
                BookDetails = book.GetDetails();
            }
            else
            {
                BookDetails = "No matching book found in library.";
            }
        }

        private bool CanReturn(object obj)
        {
            return !string.IsNullOrWhiteSpace(BookId);
        }

        private void ExecuteReturn(object obj)
        {
            var library = _libraryService.Library;
            string targetId = BookId.Trim();

            Book book = library.SearchBookById(targetId);

            if (book == null)
            {
                IsError = true;
                StatusMessage = $"Failed: Book with ID '{targetId}' does not exist.";
                return;
            }

            // Perform returning operation
            bool success = library.ReturnBook(targetId);

            if (success)
            {
                IsError = false;
                StatusMessage = $"Success! You returned '{book.Title}'. ";
                // Refresh details to show increased quantity
                LookupBookDetails();
            }
            else
            {
                IsError = true;
                StatusMessage = "Failed: Could not complete return.";
            }
        }
    }
}
