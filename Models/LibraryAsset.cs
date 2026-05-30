using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// OOP Principle: ABSTRACTION (Abstract Class) and POLYMORPHISM
    /// This is an abstract class representing any item or asset in the library (like Books, Journals, DVDs).
    /// You CANNOT create an object of this class directly (e.g., 'new LibraryAsset()' will fail).
    /// It serves as a blueprint containing shared properties and methods for all derived items.
    /// </summary>
    public abstract class LibraryAsset
    {
        // Encapsulation: Private backing fields
        private string _id;
        private string _title;

        public string Id
        {
            get { return _id; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Asset ID cannot be empty.");
                _id = value.Trim(); 
            }
        }

        public string Title
        {
            get { return _title; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value.Trim(); 
            }
        }

        /// <summary>
        /// Constructor for the abstract class. Called by derived class constructors.
        /// </summary>
        protected LibraryAsset(string id, string title)
        {
            Id = id;
            Title = title;
        }

        /// <summary>
        /// OOP Principle: ABSTRACTION (Abstract Method)
        /// Abstract methods have NO body/implementation in the base class.
        /// EVERY derived class (like Book) is FORCED to implement this method in its own way.
        /// </summary>
        public abstract string GetAssetSummary();

        /// <summary>
        /// OOP Principle: POLYMORPHISM (Virtual Method)
        /// Virtual methods HAVE a default implementation in the base class.
        /// Derived classes CAN choose to override it to change its behavior, but they don't have to.
        /// </summary>
        public virtual string GetDetails()
        {
            return $"Asset ID: {Id}, Title: {Title}";
        }
    }
}
