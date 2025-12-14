using System;
using System.Windows;
using StrigidaeFlightJournal.Infrastructure;
using StrigidaeFlightJournal.Services;

namespace StrigidaeFlightJournal.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly Action _onRegistered;
        private readonly Action _onGoToLogin;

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

        private string _confirmPassword = string.Empty;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(); }
        }

        private string _fullName = string.Empty;
        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }

        public RelayCommand RegisterCommand { get; }
        public RelayCommand GoToLoginCommand { get; }

        public RegisterViewModel(AuthService authService, Action onRegistered, Action onGoToLogin)
        {
            _authService = authService;
            _onRegistered = onRegistered;
            _onGoToLogin = onGoToLogin;

            RegisterCommand = new RelayCommand(_ => DoRegister());
            GoToLoginCommand = new RelayCommand(_ => _onGoToLogin());
        }

        private void DoRegister()
        {
            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Пароль и подтверждение пароля не совпадают.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var success = _authService.Register(Login, Password, FullName, out string errorMessage);

            if (!success)
            {
                MessageBox.Show(errorMessage, "Ошибка регистрации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);

            _onRegistered();
        }
    }
}
