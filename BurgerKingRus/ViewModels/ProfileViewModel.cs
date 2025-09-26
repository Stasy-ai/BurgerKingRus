using BurgerKingRus.Models;
using BurgerKingRus.Services;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BurgerKingRus.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private readonly IUserService _userService;
        private User _currentUser;

        public ProfileViewModel()
        {
            _userService = new UserService();
            LoadUserCommand = new RelayCommand(async _ => await LoadUserData());
            SaveCommand = new RelayCommand(async _ => await SaveUserData());

            _ = LoadUserData();
        }

        // Конструктор с параметром для MainViewModel
        public ProfileViewModel(User user)
        {
            _userService = new UserService();
            CurrentUser = user;
            SaveCommand = new RelayCommand(async _ => await SaveUserData());
        }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                OnPropertyChanged(nameof(UserInfo));
            }
        }

        public string UserInfo => CurrentUser != null
            ? $"Имя: {CurrentUser.FullName}\nРоль: {CurrentUser.Role}\nEmail: {CurrentUser.Email}\nТелефон: {CurrentUser.Phone}"
            : "Данные пользователя не загружены";

        public ICommand LoadUserCommand { get; }
        public ICommand SaveCommand { get; }

        private async Task LoadUserData()
        {
            try
            {
                CurrentUser = await _userService.GetCurrentUserAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки профиля: {ex.Message}", "Ошибка");
            }
        }

        private async Task SaveUserData()
        {
            if (CurrentUser != null)
            {
                var result = await _userService.UpdateUserAsync(CurrentUser);
                if (result)
                {
                    MessageBox.Show("Данные сохранены успешно!", "Успех");
                }
                else
                {
                    MessageBox.Show("Ошибка сохранения данных", "Ошибка");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}