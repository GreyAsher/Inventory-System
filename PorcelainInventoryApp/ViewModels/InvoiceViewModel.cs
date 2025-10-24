using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using AppService.Interfaces;
using Domain.Entities;
using MvvmHelpers;

namespace PorcelainInventoryApp.ViewModels
{
    public class InvoiceViewModel : BaseViewModel
    {
        private readonly IInvoiceService _invoiceService;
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
                    InvoicesView.Refresh();
                }
            }
        }
        public ObservableCollection<Invoice> Invoices { get; set; }
        public ICollectionView InvoicesView { get; }
        public ICommand RefreshCommand { get; }
        public InvoiceViewModel(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
            Invoices = new ObservableCollection<Invoice>();
            InvoicesView = CollectionViewSource.GetDefaultView(Invoices);
            InvoicesView.Filter = FilterInvoices;
            RefreshCommand = new RelayCommand(async () => await LoadInvoices());
            _ = LoadInvoices();
        }
        private bool FilterInvoices(object obj)
        {
            if (obj is Invoice invoice)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;
                return (invoice.Customer?.FullName?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (invoice.TotalAmount.ToString().IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (invoice.DateIssued.ToString("d").IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            return false;
        }
        private async Task LoadInvoices()
        {
            try
            {
                Invoices.Clear();
                var invoiceList = await _invoiceService.GetAllInvoicesAsync();
                if (invoiceList == null)
                {
                    Console.WriteLine("No invoices found in the database.");
                    return;
                }
                foreach (var invoice in invoiceList)
                {
                    Invoices.Add(invoice);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching invoices from database: " + ex.Message);
            }
        }
    }
}
