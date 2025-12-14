using System;
using System.Windows;
using StrigidaeFlightJournal.Infrastructure;
using StrigidaeFlightJournal.Models;
using StrigidaeFlightJournal.Services;

namespace StrigidaeFlightJournal.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly Action<Pilot> _onLoginSuccess;
        private readonly Action _onGoToRegister;

        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public RelayCommand LoginCommand { get; }
        public RelayCommand GoToRegisterCommand { get; }

        public LoginViewModel(AuthService authService, Action<Pilot> onLoginSuccess, Action onGoToRegister)
        {
            _authService = authService;
            _onLoginSuccess = onLoginSuccess;
            _onGoToRegister = onGoToRegister;

            LoginCommand = new RelayCommand(_ => DoLogin());
            GoToRegisterCommand = new RelayCommand(_ => _onGoToRegister());
        }

        private void DoLogin()
        {
            var pilot = _authService.Login(Login, Password);

            if (pilot == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _onLoginSuccess(pilot);
        }
    }
}
