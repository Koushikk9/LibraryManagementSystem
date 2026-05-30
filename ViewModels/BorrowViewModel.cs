using System;
using System.Windows.Input;
using LibraryManagementSystem.Commands;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// BorrowViewModel handles borrowing a book.
    /// It shows real-time book lookup as the user types (Two-way binding power!) 
    /// and performs stock reduction.
    /// </summary>
    public class BorrowViewModel : BaseViewModel
    {
        private string _bookId;
        private string _bookDetails;
        private string _statusMessage;
        private bool _isError;

        // Two-way binding for Book ID textbox.
        public string BookId
        {
            get { return _bookId; }
            set
            {
                if (SetProperty(ref _bookId, value))
                {
                    // Every time the user types or edits the Book ID,
                    // we immediately trigger a lookup to show them the book details.
                    LookupBookDetails();
                }
            }
        }

        // One-way binding to show book description.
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

        public ICommand BorrowCommand { get; }

        private readonly LibraryService _libraryService;

        public BorrowViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;
            BorrowCommand = new RelayCommand(ExecuteBorrow, CanBorrow);
        }

        /// <summary>
        /// Looks up book details based on current ID input.
        /// </summary>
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
                // OOP Principle: POLYMORPHISM (Method Overriding)
                // calls overridden GetDetails in Book class!
                BookDetails = book.GetDetails();
            }
            else
            {
                BookDetails = "No matching book found in library.";
            }
        }

        /// <summary>
        /// Command validator: Can the user click borrow?
        /// Only returns true if a Book ID is entered.
        /// </summary>
        private bool CanBorrow(object obj)
        {
            return !string.IsNullOrWhiteSpace(BookId);
        }

        /// <summary>
        /// Execution logic for borrowing a book.
        /// </summary>
        private void ExecuteBorrow(object obj)
        {
            var library = _libraryService.Library;
            string targetId = BookId.Trim();

            Book book = library.SearchBookById(targetId);

            if (book == null)
            {
                IsError = true;
                StatusMessage = $"Book with ID '{targetId}' does not exist.";
                return;
            }

            if (book.Quantity <= 0)
            {
                IsError = true;
                StatusMessage = $"'{book.Title}' is currently out of stock!";
                return;
            }

            // Perform borrowing operation
            bool success = library.BorrowBook(targetId);

            if (success)
            {
                IsError = false;
                StatusMessage = $"Success! You borrowed '{book.Title}'.";
                // Refresh details to show decreased quantity
                LookupBookDetails();
            }
            else
            {
                IsError = true;
                StatusMessage = "Failed: Could not complete borrowing operation.";
            }
        }
    }
}
