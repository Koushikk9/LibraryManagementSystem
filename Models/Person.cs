using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// OOP Principle: INHERITANCE (Base Class) and ENCAPSULATION
    /// The Person class represents a generic person in the system.
    /// It contains basic characteristics like a name. It is not instantiated directly;
    /// instead, other specialized classes (like User) will inherit from it.
    /// </summary>
    public class Person
    {
        // OOP Principle: ENCAPSULATION (Data Hiding)
        // We use a private backing field. Code outside this class cannot touch or modify this
        // variable directly. This prevents unauthorized modification or invalid states.
        private string _fullName;

        /// <summary>
        /// OOP Principle: ENCAPSULATION (Public Properties)
        /// We expose the private variable via a public property.
        /// This property controls how the private data is read and written.
        /// </summary>
        public string FullName
        {
            get 
            { 
                return _fullName; 
            }
            set 
            {
                // Encapsulation allows validation before writing!
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty or null.");
                }
                _fullName = value.Trim();
            }
        }

        /// <summary>
        /// Constructor for the Person class.
        /// </summary>
        public Person(string fullName)
        {
            FullName = fullName; // Triggers the setter and its validation.
        }
    }
}
