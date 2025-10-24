using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using AppService.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using PorcelainInventoryApp.ViewModels;
using PorcelainInventoryApp.Views.AddWindows;
using PorcelainInventoryApp.Views.ViewWindows;

namespace PorcelainInventoryApp.Views
{
    /// <summary>
    /// Interaction logic for SalesControl.xaml
    /// </summary>
    public partial class SalesControl : UserControl
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IProductService _productService;
        private readonly Invoice invoice;

        public SalesControl(IInvoiceService invoiceService, IProductService productService)
        {
            InitializeComponent();
            _invoiceService = invoiceService;
            _productService = productService;
            DataContext = new InvoiceViewModel(invoiceService);
            Loaded += SalesControl_Loaded;
        }
        private void SalesControl_Loaded(object sender, RoutedEventArgs e)
        {
            SortComboBox.SelectedIndex = 0;
            ApplyCurrentSort();

        }
        private void AddInvoiceButton_Click(object sender, RoutedEventArgs e)
        {
            var addInvoiceWindow = App.ServiceProvider.GetRequiredService<AddInvoiceWindow>();

            addInvoiceWindow.InvoiceSaved += async (s, e) =>
            {
                await LoadSalesData();

            };
            addInvoiceWindow.Show();
        }

        private async Task LoadSalesData()
        {
            try
            {
                int currentSortIndex = SortComboBox.SelectedIndex;
                var salesData = await _invoiceService.GetAllInvoicesAsync();

                foreach (var invoice in salesData)
                {
                    if (invoice.Customer == null && invoice.CustomerID.HasValue)
                    {
                        invoice.Customer = await _invoiceService.GetCustomerByIdAsync(invoice.CustomerID.Value);
                    }
                }

                if (DataContext is InvoiceViewModel vm)
                {
                    vm.Invoices.Clear();
                    foreach (var invoice in salesData)
                        vm.Invoices.Add(invoice);

                    SortComboBox.SelectedIndex = currentSortIndex;
                    ApplyCurrentSort();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyCurrentSort();
        }
        private void ApplyCurrentSort()
        {
            if (DataContext is InvoiceViewModel vm)
            {
                var selected = (SortComboBox.SelectedItem as ComboBoxItem)?.Content as string;
                if (string.IsNullOrEmpty(selected)) selected = "Date"; // Default sort

                var sorted = vm.Invoices.ToList();

                switch (selected)
                {
                    case "Date":
                        sorted = sorted.OrderByDescending(i => i.DateIssued).ToList();
                        break;
                    case "Total Amount":
                        sorted = sorted.OrderByDescending(i => i.TotalAmount).ToList();
                        break;
                    case "Customer Name":
                        sorted = sorted.OrderBy(i => i.Customer != null ? i.Customer.FullName : string.Empty).ToList();
                        break;
                }

                vm.Invoices.Clear();
                foreach (var invoice in sorted)
                    vm.Invoices.Add(invoice);
            }
        }
        private void ViewInvoiceInfo_Click(object sender, RoutedEventArgs e)
        {
            var selectedInvoice = dgSales.SelectedItem as Invoice;
            if (selectedInvoice == null)
            {
                MessageBox.Show("No invoice selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            InvoiceInfoWindow invoiceInfoWindow = new InvoiceInfoWindow(selectedInvoice);
            invoiceInfoWindow.Show();
        }
        private async void DeleteInvoice_Click(object sender, RoutedEventArgs e)
        {
            var selectedInvoice = dgSales.SelectedItem as Invoice;
            if (selectedInvoice == null)
            {
                MessageBox.Show("No invoice selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show("Are you sure you want to delete this invoice?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                await _invoiceService.DeleteInvoiceAsync(selectedInvoice.InvoiceID);
                await LoadSalesData();
            }

        }
    }
}



