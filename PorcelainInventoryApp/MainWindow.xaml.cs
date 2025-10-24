using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AppService.Interfaces;
using Domain.Entities;
using PorcelainInventoryApp.ViewModels;
using PorcelainInventoryApp.Views;

namespace PorcelainInventoryApp
{
    public partial class MainWindow : Window
    {
        // Make these internal so other classes like CategoryManagementControl can access them
        internal readonly ICustomerService _customerService;
        internal readonly IProductService _productService;
        internal readonly ISupplierService _supplierService;
        internal readonly ICategoryService _categoryService;
        internal readonly ISalesTransactionService _salesTransactionService;
        internal readonly ISalesReportService _salesReportService;
        internal readonly IInvoiceService _invoiceService;
        internal readonly IUserService _userRepository;

        internal readonly CategoryViewModel _categoryViewModel;
        internal readonly SupplierViewModel _supplierViewModel;
        internal readonly CustomerViewModel _customerViewModel;

        internal readonly Customer _customer;
        internal readonly Supplier _supplier;
        internal readonly Invoice _invoice;

        public MainWindow(
            ICustomerService customerService,
            IProductService productService,
            ICategoryService categoryService,
            ISupplierService supplierService,
            ISalesReportService salesReportService,
            IInvoiceService invoiceService,
            ISalesTransactionService salesTransactionService,
            CategoryViewModel categoryViewModel)
        {
            InitializeComponent();

            // Assign services
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _supplierService = supplierService ?? throw new ArgumentNullException(nameof(supplierService));
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
            _salesReportService = salesReportService ?? throw new ArgumentNullException(nameof(salesReportService));
            _invoiceService = invoiceService ?? throw new ArgumentNullException(nameof(invoiceService));
            _salesTransactionService = salesTransactionService ?? throw new ArgumentNullException(nameof(salesTransactionService));
            _categoryViewModel = categoryViewModel ?? throw new ArgumentNullException(nameof(categoryViewModel));

            // Initialize the dashboard on startup
            var dashboardViewModel = new DashboardViewModel(
                _productService,
                _salesTransactionService,
                _invoiceService,
                _supplierService);

            MainContent.Content = new DashboardControl(dashboardViewModel);
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            var dashboardViewModel = new DashboardViewModel(
                _productService,
                _salesTransactionService,
                _invoiceService,
                _supplierService);

            MainContent.Content = new DashboardControl(dashboardViewModel);
        }

        private void CustomerButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CustomerControl(_customerViewModel, _customerService, _customer);
        }

        private void ProductButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ProductControl(_productService, _categoryService, _categoryViewModel);
        }

        private void SupplierButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new SupplierControl(_supplierViewModel, _supplierService, _supplier);
        }

        private void StockButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new StockManagementControl(_productService);
        }

        private void SalesButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new SalesControl(_invoiceService, _productService);
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ReportControl(_invoiceService, _customerService);
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private bool IsMaximized = false;

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (IsMaximized)
                {
                    this.WindowState = WindowState.Normal;
                    this.Width = 1000;
                    this.Height = 720;
                    IsMaximized = false;
                }
                else
                {
                    this.WindowState = WindowState.Maximized;
                    IsMaximized = true;
                }
            }
        }
    }
}
