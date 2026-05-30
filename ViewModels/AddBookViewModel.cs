using System;
using System.Windows.Input;
using LibraryManagementSystem.Commands;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.ViewModels
{
    /// <summary>
    /// AddBookViewModel handles the logical state for the "Add Book" interface.
    /// It validates the input fields, handles parsing, and instantiates a new Book object.
    /// </summary>
    public class AddBookViewModel : BaseViewModel
    {
        private string _bookId;
        private string _bookName;
        private string _authorName;
        private string _category;
        private string _quantityText; // String binding to handle custom parsing validation safely!
        private string _statusMessage;
        private bool _isError; // Determines if the status text is red or green

        // Bindable properties
        public string BookId
        {
            get { return _bookId; }
            set { SetProperty(ref _bookId, value); }
        }

        public string BookName
        {
            get { return _bookName; }
            set { SetProperty(ref _bookName, value); }
        }

        public string AuthorName
        {
            get { return _authorName; }
            set { SetProperty(ref _authorName, value); }
        }

        public string Category
        {
            get { return _category; }
            set { SetProperty(ref _category, value); }
        }

        public string QuantityText
        {
            get { return _quantityText; }
            set { SetProperty(ref _quantityText, value); }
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

        public ICommand AddBookCommand { get; }

        private readonly LibraryService _libraryService;

        public AddBookViewModel(LibraryService libraryService)
        {
            _libraryService = libraryService;
            AddBookCommand = new RelayCommand(ExecuteAddBook);
        }

        private void ExecuteAddBook(object obj)
        {
            // 1. Basic validation - Are fields filled?
            if (string.IsNullOrWhiteSpace(BookId) ||
                string.IsNullOrWhiteSpace(BookName) ||
                string.IsNullOrWhiteSpace(AuthorName) ||
                string.IsNullOrWhiteSpace(Category) ||
                string.IsNullOrWhiteSpace(QuantityText))
            {
                IsError = true;
                StatusMessage = "All fields are required! Please fill out every box.";
                return;
            }

            // 2. Parse validation - Is quantity a positive integer?
            if (!int.TryParse(QuantityText.Trim(), out int parsedQuantity) || parsedQuantity < 0)
            {
                IsError = true;
                StatusMessage = "Quantity must be a valid, positive integer (e.g., 0, 5, 10).";
                return;
            }

            try
            {
                // Retrieve the library
                var library = _libraryService.Library;

                // OOP Concept: Instantiating a new Book object (Object creation)
                Book newBook = new Book(
                    BookId.Trim().ToUpper(),
                    BookName.Trim(),
                    AuthorName.Trim(),
                    Category.Trim(),
                    parsedQuantity
                );

                // Add the book to our global collection
                library.AddBook(newBook);

                // Success
                IsError = false;
                StatusMessage = $"Success! Added '{newBook.Title}' to the catalog.";

                // Clear input fields
                BookId = string.Empty;
                BookName = string.Empty;
                AuthorName = string.Empty;
                Category = string.Empty;
                QuantityText = string.Empty;
            }
            catch (InvalidOperationException ex)
            {
                // This triggers if the ID already exists in the library
                IsError = true;
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                // General error handling
                IsError = true;
                StatusMessage = $"Error: {ex.Message}";
            }
        }
    }
}
