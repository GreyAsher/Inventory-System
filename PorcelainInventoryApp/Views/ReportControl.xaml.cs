using System.Windows.Controls;
using AppService.Interfaces;
using PorcelainInventoryApp.ViewModels;

namespace PorcelainInventoryApp.Views
{
    public partial class ReportControl : UserControl
    {
        public ReportControl(IInvoiceService invoiceService, ICustomerService customerService)
        {
            InitializeComponent();
            DataContext = new ReportViewModel(invoiceService, customerService);

            Loaded += async (s, e) =>
            {
                if (DataContext is ReportViewModel viewModel)
                {
                    await viewModel.InitializeAsync();
                    ApplyCurrentSort();
                }
            };
        }
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyCurrentSort();
        }
        private void ApplyCurrentSort()
        {
            if (DataContext is ReportViewModel vm)
            {
                var selected = (SortComboBox.SelectedItem as ComboBoxItem)?.Content as string;
                if (string.IsNullOrEmpty(selected)) selected = "Date"; // Default sort

                var sorted = vm.SalesReports.ToList();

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

                vm.SalesReports.Clear();
                foreach (var invoice in sorted)
                    vm.SalesReports.Add(invoice);

            }
        }
    }
}
