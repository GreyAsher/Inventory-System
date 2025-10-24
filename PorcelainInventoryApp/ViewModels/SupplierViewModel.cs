using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AppService.Interfaces;
using Domain.Entities;
using System.Windows.Input;
using MvvmHelpers;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;

namespace PorcelainInventoryApp.ViewModels
{
    public class SupplierViewModel : BaseViewModel
    {
        public readonly ISupplierService _supplierService;
        private readonly SemaphoreSlim _loadSemaphore = new SemaphoreSlim(1, 1);
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    SuppliersView.Refresh();
                }
            }
        }

        public ObservableCollection<Supplier> Suppliers { get; set; }
        public ICollectionView SuppliersView { get; }


        public ICommand RefreshCommand { get; }
        public SupplierViewModel DataContext { get; private set; }

        public SupplierViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;
            Suppliers = new ObservableCollection<Supplier>();
            SuppliersView = CollectionViewSource.GetDefaultView(Suppliers);
            SuppliersView.Filter = FilterSuppliers;
            RefreshCommand = new RelayCommand(async () => await LoadSuppliers());
            _ = LoadSuppliers();
        }
        private bool FilterSuppliers(object obj)
        {
            if (obj is Supplier supplier)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;
                return (supplier.SupplierName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (supplier.ContactNumber?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (supplier.Address?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            return false;
        }
        private async Task LoadSuppliers()
        {
            await _loadSemaphore.WaitAsync();
            try
            {
                var supplierList = await _supplierService.GetAllSuppliersAsync();

                // Update the collection on the UI thread
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Suppliers.Clear();
                    foreach (var supplier in supplierList)
                    {
                        Suppliers.Add(supplier);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading suppliers: " + ex.Message);
            }
            finally
            {
                _loadSemaphore.Release();
            }
        }

        public async Task DeleteSupplier(Supplier supplier)
        {
            if (supplier == null) return;
            try
            {
                await _supplierService.DeleteSupplierAsync(supplier.SupplierID);

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Suppliers.Remove(supplier);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting supplier: " + ex.Message);
            }
        }
    }
}
