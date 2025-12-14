using System.Windows;
using StrigidaeFlightJournal.Models;
using StrigidaeFlightJournal.Services;
using StrigidaeFlightJournal.ViewModels;
using StrigidaeFlightJournal.Views;

namespace StrigidaeFlightJournal
{
    public partial class MainWindow : Window
    {
        private readonly AuthService _authService = new AuthService();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ShowLogin();
        }

        private void ShowLogin()
        {
            var view = new LoginView();
            var vm = new LoginViewModel(
                authService: _authService,
                onLoginSuccess: pilot => ShowFlightLog(pilot),
                onGoToRegister: () => ShowRegister()
            );
            view.DataContext = vm;
            MainContent.Content = view;
        }

        private void ShowRegister()
        {
            var view = new RegisterView();
            var vm = new RegisterViewModel(
                authService: _authService,
                onRegistered: () => ShowLogin(),
                onGoToLogin: () => ShowLogin()
            );
            view.DataContext = vm;
            MainContent.Content = view;
        }

        private void ShowFlightLog(Pilot pilot)
        {
            var view = new FlightLogView();
            var vm = new FlightLogViewModel(
                pilot,
                onLogout: () => ShowLogin()
            );
            view.DataContext = vm;
            MainContent.Content = view;
        }
    }
}
