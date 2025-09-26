using BurgerKingRus.Services;
using BurgerKingRus.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BurgerKingRus.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = new LoginViewModel(new AuthService());
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.Password = PasswordBox.Password;
            }
        }


    }
}