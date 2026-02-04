using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BurgerKingRus.Services;
using BurgerKingRus.Views;

namespace BurgerKingRus.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username = "";
        private string _password = "";
        private readonly IAuthService _authService;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
            LoginCommand = new RelayCommand(ExecuteLogin, CanLogin);
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        public ICommand LoginCommand { get; }

        private void ExecuteLogin(object parameter)
        {
            if (_authService.Login(Username, Password))
            {
                MessageBox.Show("Успешный вход!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                // Здесь откроем главное окно
                OpenMainWindow();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

		private void ExecuteLogin(object parameter)
		{
			if (_authService.Login(Username, Password))
			{
				MessageBox.Show("Успешный вход!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
				// Здесь откроем главное окно
				OpenMainWindow();
			}
			else
			{
				MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ExecuteLogin(object parameter)
		{
			if (_authService.Login(Username, Password))
			{
				MessageBox.Show("Успешный вход!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
				// Здесь откроем главное окно
				OpenMainWindow();
			}
			else
			{
				MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ExecuteLogin(object parameter)
		{
			if (_authService.Login(Username, Password))
			{
				MessageBox.Show("Успешный вход!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
				// Здесь откроем главное окно
				OpenMainWindow();
			}
			else
			{
				MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private bool CanLogin(object parameter) => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();

            // Закрываем окно авторизации
            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginWindow) window.Close();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}