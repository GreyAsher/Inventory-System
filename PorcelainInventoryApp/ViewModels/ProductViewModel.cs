using AppService.Interfaces;
using Domain.Entities;
using System.Collections.ObjectModel;
using MvvmHelpers;
using System.Windows.Input;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;

namespace PorcelainInventoryApp.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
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
                    ProductsView.Refresh();
                }
            }
        }
        public ICollectionView ProductsView { get; }
        public ObservableCollection<Product> Products { get; set; }

        public ICommand RefreshCommand { get; }
        public ProductViewModel DataContext { get; private set; }

        public ProductViewModel(IProductService productService)
        {
            _productService = productService;
            Products = new ObservableCollection<Product>();
            RefreshCommand = new RelayCommand(async () => await LoadProducts());
     
            ProductsView = CollectionViewSource.GetDefaultView(Products);
            ProductsView.Filter = FilterProducts;
            _ = LoadProducts();
        }

        private async Task LoadProducts()
        {
            await _loadSemaphore.WaitAsync();
            try
            {
                var productList = await _productService.GetAllProductsAsync();

                // Update the collection on the UI thread
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Products.Clear();
                    foreach (var product in productList)
                    {
                        if (product.ProductImage == null || product.ProductImage.Length == 0)
                        {
                            Console.WriteLine($"Product {product.ProductName} has NO image data!");
                        }
                        Products.Add(product);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading products: " + ex.Message);
            }
            finally
            {
                _loadSemaphore.Release();
            }
        }
        private bool FilterProducts(object obj)
        {
            if (obj is Product product)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;
                return product.ProductName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0
                    || product.Category?.CategoryName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }
    }
}
