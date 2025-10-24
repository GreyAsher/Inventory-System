using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AppService.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using PorcelainInventoryApp.ViewModels;
using PorcelainInventoryApp.Views;
using PorcelainInventoryApp.Views.AddWindows;

namespace PorcelainInventoryApp.Views
{
    /// <summary>
    /// Interaction logic for SupplierControl.xaml
    /// </summary>
    public partial class SupplierControl : UserControl
    {
        private readonly ISupplierService _supplierService;
        private readonly SupplierViewModel _supplierViewModel;
        private readonly Supplier _supplier;
        public SupplierControl(SupplierViewModel supplierViewModel, ISupplierService supplierService, Supplier supplier)
        {
            InitializeComponent();
            _supplierService = supplierService;
            _supplier = supplier;
            _supplierViewModel = supplierViewModel;
            DataContext = new SupplierViewModel(_supplierService);
            Loaded += SupplierControl_Loaded;
        }

      
        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            var addSupplierWindow = new AddSupplierWindow(_supplierService, _supplier);
            addSupplierWindow.ShowDialog();
            DataContext = new SupplierViewModel(_supplierService);
            ApplyCurrentSort();
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is Supplier supplier)
            {
                var confirm = MessageBox.Show($"Are you sure you want to delete '{supplier.SupplierName}'?",
                                               "Confirm Delete",
                                               MessageBoxButton.YesNo,
                                               MessageBoxImage.Warning);
                if (confirm == MessageBoxResult.Yes)
                {
                    await _supplierService.DeleteSupplierAsync(supplier.SupplierID);
                    DataContext = new SupplierViewModel(_supplierService);
                    MessageBox.Show("Supplier deleted successfully!", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);
                    ApplyCurrentSort();
                }
               
            }
        }
        private void SupplierControl_Loaded(object sender, RoutedEventArgs e)
        {
            SortComboBox.SelectedIndex = 0;
            ApplyCurrentSort();

        }
        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is Supplier supplier)
            {
                var editSupplierWindow = new AddSupplierWindow(_supplierService, supplier);
                editSupplierWindow.ShowDialog();
                DataContext = new SupplierViewModel(_supplierService);
                ApplyCurrentSort();
            }
        }
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyCurrentSort();
        }

        private void ApplyCurrentSort()
        {
            if (DataContext is SupplierViewModel vm)
            {
                var selected = (SortComboBox.SelectedItem as ComboBoxItem)?.Content as string;
                if (string.IsNullOrEmpty(selected)) selected = "Name";

                var sorted = vm.Suppliers.ToList();

                switch (selected)
                {
                    case "Name":
                        sorted = sorted.OrderBy(c => c.SupplierName).ToList();
                        break;
                    case "Date Added":
                        sorted = sorted.OrderByDescending(c => c.DateAdded).ToList();
                        break;
                }

                vm.Suppliers.Clear();
                foreach (var c in sorted)
                    vm.Suppliers.Add(c);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
