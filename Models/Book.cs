using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// OOP Principle: INHERITANCE, ABSTRACTION & POLYMORPHISM (Method Overriding)
    /// Book is a concrete derived class that inherits from the abstract base class LibraryAsset.
    /// It implements the abstract methods and overrides the virtual methods to customize behavior.
    /// </summary>
    public class Book : LibraryAsset
    {
        // Encapsulation: Private backing fields
        private string _author;
        private string _category;
        private int _quantity;

        public string Author
        {
            get { return _author; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author name cannot be empty.");
                _author = value.Trim(); 
            }
        }

        public string Category
        {
            get { return _category; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category cannot be empty.");
                _category = value.Trim(); 
            }
        }

        public int Quantity
        {
            get { return _quantity; }
            set 
            { 
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative.");
                _quantity = value; 
            }
        }

        /// <summary>
        /// Constructor for Book. Calls base constructor with ID and Title,
        /// then sets its own properties.
        /// </summary>
        public Book(string id, string title, string author, string category, int quantity) 
            : base(id, title)
        {
            Author = author;
            Category = category;
            Quantity = quantity;
        }

        /// <summary>
        /// OOP Principle: ABSTRACTION (Implementing Abstract Method)
        /// We must override and implement GetAssetSummary since it was abstract in the base class.
        /// </summary>
        public override string GetAssetSummary()
        {
            return $"Book: {Title} by {Author}";
        }

        /// <summary>
        /// OOP Principle: POLYMORPHISM (Method Overriding)
        /// We override the virtual 'GetDetails' method from the base class to provide
        /// more detailed information specific to a Book.
        /// 'base.GetDetails()' calls the parent's implementation, and we append to it.
        /// </summary>
        public override string GetDetails()
        {
            return $"{base.GetDetails()}, Author: {Author}, Category: {Category}, Available Quantity: {Quantity}";
        }
    }
}
