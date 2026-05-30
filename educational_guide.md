# Educational Guide: WPF Library Management System (MVVM)

Welcome to the **Library Management System** learning project! This application is designed specifically as an educational project for students learning desktop development in C#, XAML, WPF, and the **MVVM (Model-View-ViewModel)** architectural pattern.

This guide explains all the fundamental Software Engineering, OOP, and WPF concepts implemented in this application, making it highly valuable for learning and college submissions.

---

## 1. Project Folder Structure & Purpose

In professional .NET development, keeping files organized is critical. Our project has been structured into distinct directories, each serving a specific architectural purpose:

```
LibraryManagementSystem/
├── Models/              # Core business entities, data storage structures, and pure OOP classes.
├── Views/               # The visual interface (XAML and Code-Behind).
├── ViewModels/          # The logic coordinator mapping data between Views and Models.
├── Commands/            # Directs button clicks in XAML to C# methods in ViewModels.
├── Services/            # Shared business layer services (handles cross-view state).
├── App.xaml             # Global resources, application startup settings, and view navigation routes.
└── MainWindow.xaml      # The main window frame that acts as our shell layout.
```

---

## 2. Object-Oriented Programming (OOP) Principles

This application provides a concrete, real-world implementation of the five core pillars of OOP:

### A. Classes and Objects
* **What is a Class?** A Class is a blueprint or template. It defines properties (data) and methods (actions) that an entity will have. 
  * *Example in Code*: Look at [Book.cs](file:///d:/test/Models/Book.cs). It defines what a "Book" is theoretically (ID, Title, Author, Category, Quantity).
* **What is an Object?** An Object is a physical "instance" of a class created in memory.
  * *Example in Code*: In [AddBookViewModel.cs](file:///d:/test/ViewModels/AddBookViewModel.cs#L82), when a user inputs data and saves, we instantiate a concrete Book:
    ```csharp
    Book newBook = new Book(BookId, BookName, AuthorName, Category, parsedQuantity);
    ```

### B. Encapsulation & Data Hiding
* **What is Encapsulation?** Encapsulation is the practice of bundling data and methods together inside a single unit (class), and restricting direct access to the internal state of that object.
* **Why use it?** It prevents external code from putting objects into an illegal state (e.g., setting a book's quantity to `-5` or its ID to `null`).
* **How we implement it (Data Hiding)**: 
  * We make variables `private` (e.g., `private int _quantity;` in [Book.cs](file:///d:/test/Models/Book.cs#L14)).
  * We expose them through `public properties` with custom **getters** and **setters** that perform input validation:
    ```csharp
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
    ```

### C. Inheritance
* **What is Inheritance?** Inheritance allows a new class (Derived Class or Child Class) to inherit all public/protected properties and behaviors from an existing class (Base Class or Parent Class), avoiding code duplication.
* **How we implement it**:
  1. **Person $\rightarrow$ User**: [Person.cs](file:///d:/test/Models/Person.cs) represents a base human (`FullName`). [User.cs](file:///d:/test/Models/User.cs) inherits from `Person` using the syntax `public class User : Person` and adds credentials (`Username`, `Password`).
  2. **LibraryAsset $\rightarrow$ Book**: [LibraryAsset.cs](file:///d:/test/Models/LibraryAsset.cs) represents a generic inventory item (`Id`, `Title`). [Book.cs](file:///d:/test/Models/Book.cs) inherits from `LibraryAsset` and adds cataloging details (`Author`, `Category`, `Quantity`).

### D. Polymorphism
Polymorphism literally means "many forms". It allows objects of different classes to be treated as if they were of a common parent class. We demonstrate both types of Polymorphism:
1. **Method Overriding (Runtime Polymorphism)**:
   * The base class [LibraryAsset.cs](file:///d:/test/Models/LibraryAsset.cs#L51) defines a `virtual` method `GetDetails()`.
   * The derived class [Book.cs](file:///d:/test/Models/Book.cs#L69) overrides it using the `override` keyword to append custom Book details:
     ```csharp
     public override string GetDetails()
     {
         return $"{base.GetDetails()}, Author: {Author}, Quantity: {Quantity}";
     }
     ```
2. **Method Overloading (Compile-time Polymorphism)**:
   * Occurs when a class has multiple methods with the exact same name but different input signatures (different parameters).
   * Look at [Library.cs](file:///d:/test/Models/Library.cs#L61-L86): we defined two overloaded search methods:
     * `public List<Book> SearchBooks(string query)` (Searches everything)
     * `public List<Book> SearchBooks(string query, string category)` (Searches within a category)

### E. Abstraction
* **What is Abstraction?** Abstraction is the process of hiding complex implementation details and exposing only the essential interface to the outer world.
* **How we implement it (Abstract Classes)**:
  * [LibraryAsset.cs](file:///d:/test/Models/LibraryAsset.cs) is declared as `public abstract class LibraryAsset`.
  * It acts as a strict structural template. You cannot create a generic asset (`new LibraryAsset()` throws a compiler error).
  * It declares an abstract method: `public abstract string GetAssetSummary();` (which has no body).
  * Every concrete derived class (like `Book`) is strictly *forced* to write its own custom implementation of `GetAssetSummary()`.

---

## 3. The MVVM Architectural Pattern

WPF applications are built using the **MVVM** pattern rather than writing all code in the "Code-Behind" (the `.xaml.cs` file). 

### Why use MVVM?
* **Separation of Concerns**: UI design (XAML) is completely separated from Business Logic (C#).
* **Testability**: ViewModels are pure C# classes, meaning you can write unit tests for your logic without launching any UI windows!
* **Maintainability**: Developers can edit the user interface styles without risk of breaking the database or search queries.

### Differences in Workflow
| Feature | Code-Behind Approach (Beginner) | MVVM Approach (Professional) |
| :--- | :--- | :--- |
| **Logic Location** | Written inside UI click handlers (`btn_Click`) in `.xaml.cs` | Written in clean methods in ViewModel class |
| **UI Updates** | Manually writing `txtBox.Text = book.Title` in C# | WPF automatically pushes/pulls changes via Data Binding |
| **Component Coupling** | High (Logic is permanently stuck to a specific UI window) | Low (The logic is decoupled and reusable in other layouts) |

---

## 4. WPF Data Binding & Auto-Updates

Data Binding is the pipeline that syncs data between our ViewModel and our XAML interface automatically.

### A. Data Binding Modes
1. **OneWay Binding**: Data flows in one direction: from the ViewModel to the View. Useful for read-only fields.
   * *Example*: The error message in [LoginView.xaml](file:///d:/test/Views/LoginView.xaml#L62) binds as `Text="{Binding ErrorMessage}"`. When the C# code changes `ErrorMessage`, the screen displays the change immediately.
2. **TwoWay Binding**: Data flows in both directions. When the property changes in C#, the UI updates. When the user types on screen, the C# property updates automatically.
   * *Example*: User credentials input in [LoginView.xaml](file:///d:/test/Views/LoginView.xaml#L32):
     ```xml
     Text="{Binding Username, UpdateSourceTrigger=PropertyChanged}"
     ```
3. **Command Binding**: Binds UI actions (like clicking a Button) directly to a C# class that implements `ICommand` inside our ViewModel.
   * *Example*: The login button in [LoginView.xaml](file:///d:/test/Views/LoginView.xaml#L53):
     ```xml
     Command="{Binding LoginCommand}"
     ```

### B. INotifyPropertyChanged: How UI Updates Automatically
If we bind a plain C# property like `public string BookName { get; set; }` to a TextBox, and we edit it in C# code, the screen will **not** change. Why? Because WPF doesn't monitor C# variables automatically.

To solve this, our ViewModels inherit from [BaseViewModel.cs](file:///d:/test/ViewModels/BaseViewModel.cs) which implements `INotifyPropertyChanged`.
Whenever a property setter is called, it triggers the `PropertyChanged` event. WPF listens for this event and instantly redraws the bound control on screen!
```csharp
private string _bookName;
public string BookName
{
    get { return _bookName; }
    set { SetProperty(ref _bookName, value); } // Automatically checks for changes and alerts WPF!
}
```

---

## 5. Collections: List vs. ObservableCollection

Our project uses two different collection types:
1. `List<Book>` (Used inside [Library.cs](file:///d:/test/Models/Library.cs#L14)): A standard, high-performance sequential array-list in C#.
2. `ObservableCollection<Book>` (Used inside [SearchViewModel.cs](file:///d:/test/ViewModels/SearchViewModel.cs#L37) and [ViewAllBooksViewModel.cs](file:///d:/test/ViewModels/ViewAllBooksViewModel.cs#L22)).

### The Difference
* A `List<T>` is a standard collection. If we add or remove a book from a `List<T>`, it does **not** fire any notification events. If a WPF `DataGrid` is bound to it, the DataGrid will remain blank or fail to show newly added rows until the page is completely reloaded.
* An `ObservableCollection<T>` is a specialized WPF collection. It automatically fires **CollectionChanged** events whenever an item is added, deleted, or cleared. WPF listens to these events and instantly draws or deletes the corresponding row inside our `DataGrid` in real-time, without requiring manual screen refreshes!

---

## 6. How Navigation Works Without Frames (ContentControl)

Many beginner WPF apps navigate by popping up new windows (`new AddBookWindow().Show()`) or using WPF Frame controls. This clutter leads to messy code and multiple floating windows.

Our project uses a modern, industry-standard **Implicit DataTemplate Navigation**:
1. **The Nav Controller**: In [MainViewModel.cs](file:///d:/test/ViewModels/MainViewModel.cs), we have a property:
   ```csharp
   public BaseViewModel CurrentViewModel { get; set; }
   ```
2. **The Layout Shell**: Inside [MainWindow.xaml](file:///d:/test/MainWindow.xaml#L131), we render this property inside a generic control:
   ```xml
   <ContentControl Content="{Binding CurrentViewModel}" />
   ```
3. **The DataTemplates**: Inside [App.xaml](file:///d:/test/App.xaml#L14), we declare mappings:
   ```xml
   <DataTemplate DataType="{x:Type viewmodels:LoginViewModel}">
       <views:LoginView />
   </DataTemplate>
   ```
When the user clicks "Sign Out", the ViewModel changes `CurrentViewModel` to a new `LoginViewModel`. WPF notices the type change, looks at our `App.xaml` map, and instantly replaces the workspace with a beautiful `LoginView`! This makes navigation 100% fluent, frame-free, and single-window based.
