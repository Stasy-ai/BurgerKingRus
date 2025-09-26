using System.ComponentModel;
using System.Windows.Input;
using BurgerKingRus.Models;
using BurgerKingRus.Services;
using BurgerKingRus.Views;

namespace BurgerKingRus.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentView;
        private readonly IAuthService _authService;

        public MainViewModel(IAuthService authService)
        {
            _authService = authService;

            // Команды меню
            ShowProfileCommand = new RelayCommand(_ => ShowProfile());
            ShowStopListCommand = new RelayCommand(_ => ShowStopList());
            ShowEmployeesCommand = new RelayCommand(_ => ShowEmployees());
            ShowScheduleCommand = new RelayCommand(_ => ShowSchedule());
            ShowRepairsCommand = new RelayCommand(_ => ShowRepairs());
            LogoutCommand = new RelayCommand(_ => Logout());

            // Начальный вид
            ShowProfile();
        }

        public User? CurrentUser => _authService.GetCurrentUser();

        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(nameof(CurrentView)); }
        }

        public ICommand ShowProfileCommand { get; }
        public ICommand ShowStopListCommand { get; }
        public ICommand ShowEmployeesCommand { get; }
        public ICommand ShowScheduleCommand { get; }
        public ICommand ShowRepairsCommand { get; }
        public ICommand LogoutCommand { get; }

        private void ShowProfile()
        {
            // Проверяем, что CurrentUser не null
            if (CurrentUser != null)
            {
                CurrentView = new ProfileView() { DataContext = new ProfileViewModel(CurrentUser) };
            }
            else
            {
                // Если пользователь не загружен, используем конструктор без параметров
                CurrentView = new ProfileView() { DataContext = new ProfileViewModel() };
            }
        }

        private void ShowStopList()
        {
            CurrentView = new StopListView() { DataContext = new StopListViewModel() };
        }

        private void ShowEmployees()
        {
            CurrentView = new EmployeesView() { DataContext = new EmployeesViewModel() };
        }

        private void ShowSchedule()
        {
            CurrentView = new ScheduleView() { DataContext = new ScheduleViewModel() };
        }

        private void ShowRepairs()
        {
            CurrentView = new RepairsView() { DataContext = new RepairsViewModel() };
        }

        private void Logout()
        {
            // Код выхода
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}