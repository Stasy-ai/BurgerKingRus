using System.Windows;
using System.Windows.Controls;

namespace BurgerKingRus.Views
{
    public partial class EmployeesView : UserControl
    {
        public EmployeesView()
        {
            InitializeComponent();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.EmployeesViewModel vm)
            {
                vm.SearchText = "";
                vm.SelectedPosition = "Все";
                vm.ActiveOnly = true;
            }
        }
    }
}