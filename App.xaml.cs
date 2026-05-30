using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// Configures Dependency Injection (DI) using Microsoft.Extensions.DependencyInjection.
    /// Resolves and shows the MainWindow on startup.
    /// </summary>
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            IServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register central services
            services.AddSingleton<LibraryService>();

            // Register ViewModels (MainViewModel is a singleton navigation host)
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<AddBookViewModel>();
            services.AddTransient<SearchViewModel>();
            services.AddTransient<BorrowViewModel>();
            services.AddTransient<ReturnViewModel>();
            services.AddTransient<ViewAllBooksViewModel>();

            // Register MainWindow with standard constructor injection
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Resolve and display the main window
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }
    }
}
