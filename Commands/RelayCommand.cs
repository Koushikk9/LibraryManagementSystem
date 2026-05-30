using System;
using System.Windows.Input;

namespace LibraryManagementSystem.Commands
{
    /// <summary>
    /// RelayCommand is a simple, reusable implementation of the ICommand interface.
    /// In MVVM, we avoid placing click events in the Code-Behind (e.g., button_Click).
    /// Instead, we use Command Binding. This class allows us to map a button's Command 
    /// property in XAML to a standard C# method in our ViewModel.
    /// </summary>
    public class RelayCommand : ICommand
    {
        // Encapsulation: Private variables to hold the action to execute and the condition to check.
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        /// <summary>
        /// Constructor for actions that can execute at any time (canExecute is always true).
        /// </summary>
        /// <param name="execute">The C# method/lambda to run when the command is triggered.</param>
        public RelayCommand(Action<object> execute) : this(execute, null)
        {
        }

        /// <summary>
        /// Constructor for actions that depend on a specific condition.
        /// </summary>
        /// <param name="execute">The C# method/lambda to run.</param>
        /// <param name="canExecute">The condition that must return true for this command to be enabled.</param>
        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            // Abstraction/Guard Clause: Verify that the execution method is not null.
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// This event notifies WPF when the conditions affecting whether the command can run have changed.
        /// CommandManager.RequerySuggested automatically listens to UI inputs (like typing or clicking)
        /// and tells the WPF system to re-evaluate the CanExecute method.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Checks if the command is allowed to execute in its current state.
        /// If this returns false, WPF will automatically disable the bound Button!
        /// </summary>
        /// <param name="parameter">Data passed from the XAML view (optional).</param>
        /// <returns>True if the command can run; otherwise, false.</returns>
        public bool CanExecute(object parameter)
        {
            // If no condition is defined, the command is always enabled.
            // Otherwise, we invoke our private predicate function.
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// This is the actual code that runs when the user clicks the bound button.
        /// </summary>
        /// <param name="parameter">Data passed from the XAML view (optional).</param>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
}
