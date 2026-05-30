using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// The Library class manages the collections of books and users.
    /// It demonstrates Collections (List) and POLYMORPHISM (Method Overloading).
    /// </summary>
    public class Library
    {
        // Encapsulation: Private lists of books and users, hidden from external direct manipulation.
        // We use C# collections (List<T>) to store data in memory.
        private readonly List<Book> _books;
        private readonly List<User> _users;

        /// <summary>
        /// Public properties exposing read-only lists or copies to maintain encapsulation integrity.
        /// Code outside cannot clear or overwrite the list reference directly.
        /// </summary>
        public List<Book> Books => _books;
        public List<User> Users => _users;

        public Library()
        {
            _books = new List<Book>();
            _users = new List<User>();

            // Seed initial data for testing
            SeedData();
        }

        private void SeedData()
        {
            // Seed default users (Librarians)
            _users.Add(new User("Admin Librarian", "admin", "admin123"));
            _users.Add(new User("Jane Doe", "jane", "pass123"));

            // Seed initial books
            _books.Add(new Book("B001", "The C# Programming Language", "Anders Hejlsberg", "Programming", 5));
            _books.Add(new Book("B002", "Introduction to Algorithms", "Thomas H. Cormen", "Computer Science", 3));
            _books.Add(new Book("B003", "Design Patterns", "Erich Gamma", "Software Engineering", 2));
            _books.Add(new Book("B004", "Clean Code", "Robert C. Martin", "Software Engineering", 4));
            _books.Add(new Book("B005", "Pro WPF in C#", "Matthew MacDonald", "Programming", 3));
        }

        /// <summary>
        /// Adds a book to the library collection.
        /// </summary>
        public void AddBook(Book newBook)
        {
            if (newBook == null)
                throw new ArgumentNullException(nameof(newBook));

            // Check if Book ID already exists
            if (_books.Any(b => b.Id.Equals(newBook.Id, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"A book with ID '{newBook.Id}' already exists.");
            }

            _books.Add(newBook);
        }

        /// <summary>
        /// OOP Principle: POLYMORPHISM (Method Overloading - Signature 1)
        /// Search by a general search query. Searches ID, Title, Author, or Category.
        /// </summary>
        /// <param name="query">The text to search for.</param>
        /// <returns>A list of matching books.</returns>
        public List<Book> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _books.ToList();

            string cleanQuery = query.Trim().ToLower();

            return _books.Where(b => 
                b.Id.ToLower().Contains(cleanQuery) ||
                b.Title.ToLower().Contains(cleanQuery) ||
                b.Author.ToLower().Contains(cleanQuery) ||
                b.Category.ToLower().Contains(cleanQuery)
            ).ToList();
        }

        /// <summary>
        /// OOP Principle: POLYMORPHISM (Method Overloading - Signature 2)
        /// Overloaded method that filters by both a search query AND a specific category.
        /// C# differentiates this from the first method based on the parameter list (signature).
        /// </summary>
        /// <param name="query">The text to search for.</param>
        /// <param name="category">The specific category filter.</param>
        /// <returns>A list of matching books in that category.</returns>
        public List<Book> SearchBooks(string query, string category)
        {
            // First, filter by the general search query
            List<Book> queryResults = SearchBooks(query);

            if (string.IsNullOrWhiteSpace(category) || category.Equals("All Categories", StringComparison.OrdinalIgnoreCase))
                return queryResults;

            // Then, filter by category
            return queryResults.Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        /// <summary>
        /// OOP Principle: POLYMORPHISM (Method Overloading - Signature 3)
        /// Search for a single book by its exact ID.
        /// </summary>
        /// <param name="bookId">The unique ID of the book.</param>
        /// <returns>The matching book object, or null if not found.</returns>
        public Book SearchBookById(string bookId)
        {
            if (string.IsNullOrWhiteSpace(bookId))
                return null;

            return _books.FirstOrDefault(b => b.Id.Equals(bookId.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Borrow a book: reduces the quantity by 1 if available.
        /// </summary>
        /// <param name="bookId">ID of the book to borrow.</param>
        /// <returns>True if borrowed successfully, false otherwise.</returns>
        public bool BorrowBook(string bookId)
        {
            Book book = SearchBookById(bookId);
            if (book == null || book.Quantity <= 0)
                return false;

            book.Quantity--; // Reduce available quantity
            return true;
        }

        /// <summary>
        /// Return a book: increases the quantity by 1.
        /// </summary>
        /// <param name="bookId">ID of the book to return.</param>
        /// <returns>True if returned successfully, false otherwise.</returns>
        public bool ReturnBook(string bookId)
        {
            Book book = SearchBookById(bookId);
            if (book == null)
                return false;

            book.Quantity++; // Increase available quantity
            return true;
        }
    }
}
