using BurgerKingRus.Services;
using BurgerKingRus.ViewModels;
using System.Windows;

namespace BurgerKingRus.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(new AuthService());
        }
    }
}