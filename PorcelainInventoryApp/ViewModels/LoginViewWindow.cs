using AppService.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace PorcelainInventoryApp.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthHandler _authHandler;

        public event PropertyChangedEventHandler PropertyChanged;
        public string Username { get; set; }
        public string Password { get; set; }

        public bool LoginSucceeded { get; private set; }

        public ICommand LoginCommand { get; }

        public LoginViewModel(AuthHandler authHandler)
        {
            _authHandler = authHandler;
            LoginCommand = new RelayCommand(Login);
        }

        private void Login()
        {
            if (_authHandler.Login(Username, Password))
            {
                LoginSucceeded = true;
            }
            else
            {
                LoginSucceeded = false;
            }
        }

    }
}
