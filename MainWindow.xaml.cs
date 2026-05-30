using System.Windows;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// In our MVVM architecture, the MainWindow code-behind acts as the shell initializer.
    /// It hooks up the MainViewModel as the DataContext, letting the WPF Data Binding 
    /// system take control of our UI and logic coordinates.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}