using System.Windows;
using AppService.Interfaces;
using AppService.Services;
using Domain.Entities;

namespace PorcelainInventoryApp.Views.AddWindows
{
    public partial class AddStockWindow : Window
    {
        private int _quantity = 0;
        private readonly Product _product;
        private readonly IProductService _productService;

        public AddStockWindow(string productName, Product product, IProductService productService)
        {

            InitializeComponent();
            _product = product;
            _productService = productService;
            txtProductName.Text = productName;
            UpdateQuantityDisplay();
        }

        private void IncrementQuantity_Click(object sender, RoutedEventArgs e)
        {
            _quantity++;
            UpdateQuantityDisplay();
        }

        private void DecrementQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (_product.StockQuantity + _quantity > 0)
            {
                _quantity--;
                UpdateQuantityDisplay();
            }
            else
            {
                MessageBox.Show("Cannot decrease stock below 0.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void UpdateQuantityDisplay()
        {
            txtQuantityToAdd.Text = _quantity.ToString();
            int potentialStock = _product.StockQuantity + _quantity;
            DecrementQuantityButton.IsEnabled = potentialStock > 0;
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (_quantity == 0)
            {
                MessageBox.Show("Please adjust the quantity before updating.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int newStock = _product.StockQuantity + _quantity;

            if (newStock < 0)
            {
                MessageBox.Show("Operation would result in negative stock. Action not allowed.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _product.StockQuantity = newStock;
            _product.DateUpdated = DateTime.Now;

            try
            {
                await _productService.UpdateProductAsync(_product);
                MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stock: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }   
    }
}
