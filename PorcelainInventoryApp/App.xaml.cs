using System.Windows;
using System.IO; // <-- Add this line
// ... other usings
using AppService.Interfaces;
using AppService.Interfaces.Repository;
using AppService.Services;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PorcelainInventoryApp.ViewModels;
using PorcelainInventoryApp.Views;
using PorcelainInventoryApp.Views.AddWindows;
using System.Globalization;
using PorcelainInventoryApp.Views.ViewWindows;
using PorcelainInventoryApp.Domain.Interfaces;
using PorcelainInventoryApp.Infrastructure.Services;
using PorcelainInventoryApp.Views.ConfirmWindows;

namespace PorcelainInventoryApp;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; }
    public static IConfiguration Configuration { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        DispatcherUnhandledException += App_DispatcherUnhandledException;


        try
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            LoadConfiguration();

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            var loginWindow = new Window1();
            bool? result = loginWindow.ShowDialog();

            if (result == true)
            {
                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                MainWindow = mainWindow;
                mainWindow.Show();

                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            else
            {
                Shutdown(); 
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }

        base.OnStartup(e);
    }
    private void LoadConfiguration()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();
    }
    private void ConfigureServices(ServiceCollection services)
    {
        try
        {

            // Use SQLite DefaultConnection
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

            //repositories
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ISalesReportRepository, SalesReportRepository>();
            services.AddScoped<ISupplierRepository, SupplierRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<ISalesTransactionRepository, SalesTransactionRepository>();

            //services
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISalesReportService, SalesReportService>();
            services.AddSingleton<IInvoiceService, InvoiceService>();
            services.AddScoped<ISalesTransactionService, SalesTransactionService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IAuthService, AuthService>();

            //viewmodel
            services.AddTransient<DashboardViewModel>();
            services.AddScoped<LoginViewModel>();
            services.AddScoped<CategoryViewModel>();
            services.AddScoped<CustomerViewModel>();
            services.AddScoped<InvoiceViewModel>();
            services.AddScoped<ProductViewModel>();
            services.AddScoped<ReportViewModel>();
            services.AddScoped<SalesTransactionViewModel>();
            services.AddScoped<SupplierViewModel>();
            services.AddScoped<ViewModelBase>();

            //windowadd
            services.AddTransient<AddInvoiceWindow>();
            services.AddTransient<AddProductWindow>();
            services.AddTransient<AddCustomerWindow>();
            services.AddTransient<AddSupplierWindow>();
            services.AddTransient<AddCategoryWindow>();
            services.AddTransient<AddStockWindow>();
            services.AddTransient<ConfirmInvoiceWindow>();
            services.AddTransient<InvoiceInfoWindow>();

            //windows
            services.AddScoped<Window1>();
            services.AddTransient<MainWindow>();
            services.AddTransient<DashboardControl>();
            services.AddScoped<SupplierControl>();
            services.AddScoped<ProductControl>();
            services.AddScoped<CustomerControl>();
            services.AddScoped<StockManagementControl>();
            services.AddScoped<CategoryManagementControl>();
            services.AddScoped<SalesControl>();
            services.AddScoped<ReportControl>();




        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while configuring services: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            throw;
        }
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"An unhandled exception occurred: {(e.ExceptionObject as Exception)?.Message}", "Unhandled Exception", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"An unhandled dispatcher exception occurred: {e.Exception.Message}", "Dispatcher Unhandled Exception", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
