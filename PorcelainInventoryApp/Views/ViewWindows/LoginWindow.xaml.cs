using AppService.Services;
using PorcelainInventoryApp.Infrastructure.Services;
using PorcelainInventoryApp.ViewModels;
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
using System.Windows.Shapes;

namespace PorcelainInventoryApp.Views.ViewWindows
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();

            var authService = new AuthService();
            var authHandler = new AuthHandler(authService);
            var vm = new LoginViewModel(authHandler);
            this.DataContext = vm;

            passwordBox.PasswordChanged += (s, e) => vm.Password = passwordBox.Password;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = passwordBox.Password;

            if (username == "admin" && password == "1234")
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Login failed: invalid credentials or user not found. Contact support if the issue persists.",
                "Authentication Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

    }
}
