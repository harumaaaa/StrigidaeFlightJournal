using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using StrigidaeFlightJournal.Infrastructure;
using StrigidaeFlightJournal.Models;
using StrigidaeFlightJournal.Services;

namespace StrigidaeFlightJournal.ViewModels
{
    public class FlightLogViewModel : BaseViewModel
    {
        private readonly FlightService _flightService = new FlightService();
        private readonly Action _onLogout;

        private Pilot _currentPilot;
        public Pilot CurrentPilot
        {
            get => _currentPilot;
            set
            {
                _currentPilot = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PilotName));
            }
        }

        public string PilotName => CurrentPilot?.FullName ?? "Неизвестный пилот";

        public ObservableCollection<FlightEntry> Flights { get; set; }
            = new ObservableCollection<FlightEntry>();

        private FlightEntry? _selectedFlight;
        public FlightEntry? SelectedFlight
        {
            get => _selectedFlight;
            set
            {
                _selectedFlight = value;
                OnPropertyChanged();
            }
        }

        private double _totalHours;
        public double TotalHours
        {
            get => _totalHours;
            set
            {
                _totalHours = value;
                OnPropertyChanged();
            }
        }

        private bool _isEditMode;
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EditModeText));
            }
        }

        public string EditModeText => IsEditMode ? "Режим: редактирование" : "Режим: добавление";

        // Поля формы
        private DateTime _newDate = DateTime.Today;
        public DateTime NewDate
        {
            get => _newDate;
            set { _newDate = value; OnPropertyChanged(); }
        }

        private string _newAircraftType = string.Empty;
        public string NewAircraftType
        {
            get => _newAircraftType;
            set { _newAircraftType = value; OnPropertyChanged(); }
        }

        private string _newDeparture = string.Empty;
        public string NewDeparture
        {
            get => _newDeparture;
            set { _newDeparture = value; OnPropertyChanged(); }
        }

        private string _newArrival = string.Empty;
        public string NewArrival
        {
            get => _newArrival;
            set { _newArrival = value; OnPropertyChanged(); }
        }

        private string _newDurationHours = string.Empty;
        public string NewDurationHours
        {
            get => _newDurationHours;
            set { _newDurationHours = value; OnPropertyChanged(); }
        }

        public RelayCommand AddFlightCommand { get; }
        public RelayCommand LogoutCommand { get; }
        public RelayCommand StartEditCommand { get; }
        public RelayCommand SaveEditCommand { get; }
        public RelayCommand CancelEditCommand { get; }
        public RelayCommand DeleteFlightCommand { get; }

        public FlightLogViewModel(Pilot pilot, Action onLogout)
        {
            CurrentPilot = pilot;
            _onLogout = onLogout;

            LoadFlights();

            AddFlightCommand = new RelayCommand(_ => AddFlight());
            LogoutCommand = new RelayCommand(_ => _onLogout());
            StartEditCommand = new RelayCommand(_ => StartEdit());
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            DeleteFlightCommand = new RelayCommand(_ => DeleteFlight());
        }

        private void LoadFlights()
        {
            Flights.Clear();
            var flightsFromDb = _flightService.GetFlightsForPilot(CurrentPilot.Id);

            foreach (var f in flightsFromDb)
            {
                Flights.Add(f);
            }

            TotalHours = _flightService.GetTotalHoursForPilot(CurrentPilot.Id);
        }

        private bool TryParseDuration(string text, out double duration)
        {
            var normalized = text.Replace(',', '.');

            return double.TryParse(
                normalized,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out duration
            );
        }

        private bool ValidateForm(out double duration)
        {
            duration = 0;

            if (string.IsNullOrWhiteSpace(NewAircraftType) ||
                string.IsNullOrWhiteSpace(NewDeparture) ||
                string.IsNullOrWhiteSpace(NewArrival) ||
                string.IsNullOrWhiteSpace(NewDurationHours))
            {
                MessageBox.Show("Заполните все поля полёта.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!TryParseDuration(NewDurationHours, out duration))
            {
                MessageBox.Show("Неверный формат длительности. Введите число (например, 1.5).", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (duration <= 0)
            {
                MessageBox.Show("Длительность должна быть больше нуля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            NewAircraftType = string.Empty;
            NewDeparture = string.Empty;
            NewArrival = string.Empty;
            NewDurationHours = string.Empty;
            NewDate = DateTime.Today;
        }

        private void AddFlight()
        {
            if (IsEditMode)
            {
                MessageBox.Show("Сейчас включён режим редактирования. Сохраните изменения или отмените редактирование.",
                    "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ValidateForm(out double duration))
                return;

            var entry = new FlightEntry
            {
                Date = NewDate,
                AircraftType = NewAircraftType,
                Departure = NewDeparture,
                Arrival = NewArrival,
                DurationHours = duration,
                PilotId = CurrentPilot.Id
            };

            _flightService.AddFlight(entry);

            // После добавления просто перезагружаем список и общий налёт
            LoadFlights();
            ClearForm();
        }

        private void StartEdit()
        {
            if (SelectedFlight == null)
            {
                MessageBox.Show("Выберите полёт для редактирования.", "Редактирование",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            IsEditMode = true;

            NewDate = SelectedFlight.Date;
            NewAircraftType = SelectedFlight.AircraftType;
            NewDeparture = SelectedFlight.Departure;
            NewArrival = SelectedFlight.Arrival;
            NewDurationHours = SelectedFlight.DurationHours.ToString(CultureInfo.InvariantCulture);
        }

        private void SaveEdit()
        {
            if (!IsEditMode)
            {
                MessageBox.Show("Режим редактирования не активен.", "Редактирование",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (SelectedFlight == null)
            {
                MessageBox.Show("Выберите полёт для редактирования.", "Редактирование",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ValidateForm(out double newDuration))
                return;

            SelectedFlight.Date = NewDate;
            SelectedFlight.AircraftType = NewAircraftType;
            SelectedFlight.Departure = NewDeparture;
            SelectedFlight.Arrival = NewArrival;
            SelectedFlight.DurationHours = newDuration;

            _flightService.UpdateFlight(SelectedFlight);

            // Перезагружаем список и общий налёт
            LoadFlights();

            ClearForm();
            IsEditMode = false;
        }

        private void CancelEdit()
        {
            if (IsEditMode)
            {
                IsEditMode = false;
                ClearForm();
            }
        }

        private void DeleteFlight()
        {
            if (SelectedFlight == null)
            {
                MessageBox.Show("Выберите полёт для удаления.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный полёт?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _flightService.DeleteFlight(SelectedFlight.Id);

            // Перезагружаем список и общий налёт
            LoadFlights();

            SelectedFlight = null;
        }
    }
}
