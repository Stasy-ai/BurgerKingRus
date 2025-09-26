using BurgerKingRus.Models;
using BurgerKingRus.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BurgerKingRus.ViewModels
{
    public class EmployeesViewModel : INotifyPropertyChanged
    {
        private readonly IEmployeeService _employeeService;
        private readonly IExcelExportService _excelService;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<Employee> _filteredEmployees;
        private string _searchText = "";
        private string _selectedPosition = "Все";
        private bool _activeOnly = true;
        private Employee _selectedEmployee;
        private Employee _editingEmployee;
        private bool _isEditing;

        public EmployeesViewModel()
        {
            _employeeService = new EmployeeService();
            _excelService = new ExcelExportService();
            _employees = new ObservableCollection<Employee>();
            _filteredEmployees = new ObservableCollection<Employee>();
            _editingEmployee = new Employee();

            LoadEmployeesCommand = new RelayCommand(async _ => await LoadEmployees());
            SearchCommand = new RelayCommand(async _ => await FilterEmployees());
            ExportToExcelCommand = new RelayCommand(async _ => await ExportToExcel());
            AddEmployeeCommand = new RelayCommand(_ => StartAddEmployee());
            EditEmployeeCommand = new RelayCommand(StartEditEmployee);
            SaveEmployeeCommand = new RelayCommand(_ => SaveEmployee());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            DeleteEmployeeCommand = new RelayCommand(DeleteEmployee);
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());

            _ = LoadEmployees();
        }

        public ObservableCollection<Employee> Employees
        {
            get => _filteredEmployees;
            set { _filteredEmployees = value; OnPropertyChanged(nameof(Employees)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }

        public string SelectedPosition
        {
            get => _selectedPosition;
            set { _selectedPosition = value; OnPropertyChanged(nameof(SelectedPosition)); }
        }

        public bool ActiveOnly
        {
            get => _activeOnly;
            set { _activeOnly = value; OnPropertyChanged(nameof(ActiveOnly)); }
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set { _selectedEmployee = value; OnPropertyChanged(nameof(SelectedEmployee)); }
        }

        public Employee EditingEmployee
        {
            get => _editingEmployee;
            set { _editingEmployee = value; OnPropertyChanged(nameof(EditingEmployee)); }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set { _isEditing = value; OnPropertyChanged(nameof(IsEditing)); }
        }

        public bool IsNotEditing => !_isEditing;

        public List<string> Positions => new List<string>
        {
            "Менеджер", "Кассир", "Повар", "Уборщик", "Охранник", "Курьер"
        };

        public List<string> PositionFilters => new List<string>
        {
            "Все", "Менеджер", "Кассир", "Повар", "Уборщик", "Охранник", "Курьер"
        };

        public ICommand LoadEmployeesCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand AddEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand ResetFiltersCommand { get; }

        public bool CanSaveEmployee => !string.IsNullOrWhiteSpace(EditingEmployee.FullName) &&
                                      !string.IsNullOrWhiteSpace(EditingEmployee.Position) &&
                                      EditingEmployee.Salary >= 0;

        private async Task LoadEmployees()
        {
            try
            {
                var employees = await _employeeService.GetEmployeesAsync();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    _employees.Clear();
                    foreach (var employee in employees)
                    {
                        _employees.Add(employee);
                    }
                });

                await FilterEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task FilterEmployees()
        {
            try
            {
                var filtered = await _employeeService.GetEmployeesAsync(SearchText, SelectedPosition, ActiveOnly);

                Application.Current.Dispatcher.Invoke(() =>
                {
                    _filteredEmployees.Clear();
                    foreach (var employee in filtered)
                    {
                        _filteredEmployees.Add(employee);
                    }
                });

                OnPropertyChanged(nameof(EmployeesCount));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFilters()
        {
            SearchText = "";
            SelectedPosition = "Все";
            ActiveOnly = true;
            _ = FilterEmployees();
        }

        private async Task ExportToExcel()
        {
            try
            {
                var fileName = $"Сотрудники_BurgerKing_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                var success = await _excelService.ExportToExcel(_filteredEmployees, fileName, "Сотрудники");
                if (success)
                {
                    MessageBox.Show($"Данные экспортированы в файл: {fileName}", "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StartAddEmployee()
        {
            EditingEmployee = new Employee { IsActive = true, HireDate = DateTime.Now };
            IsEditing = true;
        }

        private void StartEditEmployee(object parameter)
        {
            if (parameter is Employee employee)
            {
                EditingEmployee = new Employee
                {
                    Id = employee.Id,
                    FullName = employee.FullName,
                    Position = employee.Position,
                    Phone = employee.Phone,
                    Email = employee.Email,
                    HireDate = employee.HireDate,
                    Salary = employee.Salary,
                    IsActive = employee.IsActive
                };
                IsEditing = true;
            }
        }

        private async void SaveEmployee()
        {
            try
            {
                bool success;
                if (EditingEmployee.Id == 0)
                {
                    success = await _employeeService.AddEmployeeAsync(EditingEmployee);
                }
                else
                {
                    success = await _employeeService.UpdateEmployeeAsync(EditingEmployee);
                }

                if (success)
                {
                    IsEditing = false;
                    await LoadEmployees();
                    MessageBox.Show("Сотрудник сохранен успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelEdit()
        {
            IsEditing = false;
            EditingEmployee = new Employee();
        }

        private async void DeleteEmployee(object parameter)
        {
            if (parameter is Employee employee)
            {
                var result = MessageBox.Show($"Удалить сотрудника {employee.FullName}?", "Подтверждение",
                                           MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var success = await _employeeService.DeleteEmployeeAsync(employee.Id);
                    if (success)
                    {
                        await LoadEmployees();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        public string EditingFullName
        {
            get => _editingEmployee.FullName;
            set
            {
                _editingEmployee.FullName = value;
                OnPropertyChanged(nameof(EditingFullName));
                OnPropertyChanged(nameof(CanSaveEmployee));
            }
        }

        public string EditingPosition
        {
            get => _editingEmployee.Position;
            set
            {
                _editingEmployee.Position = value;
                OnPropertyChanged(nameof(EditingPosition));
                OnPropertyChanged(nameof(CanSaveEmployee));
            }
        }

        public string EditingPhone
        {
            get => _editingEmployee.Phone;
            set
            {
                _editingEmployee.Phone = value;
                OnPropertyChanged(nameof(EditingPhone));
            }
        }

        public string EditingEmail
        {
            get => _editingEmployee.Email;
            set
            {
                _editingEmployee.Email = value;
                OnPropertyChanged(nameof(EditingEmail));
            }
        }

        public decimal EditingSalary
        {
            get => _editingEmployee.Salary;
            set
            {
                _editingEmployee.Salary = value;
                OnPropertyChanged(nameof(EditingSalary));
                OnPropertyChanged(nameof(CanSaveEmployee));
            }
        }

        public bool EditingIsActive
        {
            get => _editingEmployee.IsActive;
            set
            {
                _editingEmployee.IsActive = value;
                OnPropertyChanged(nameof(EditingIsActive));
            }
        }

        public int EmployeesCount => _filteredEmployees.Count;
        public string Title => $"Управление сотрудниками (Всего: {EmployeesCount})";

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(IsEditing))
            {
                OnPropertyChanged(nameof(IsNotEditing));
            }
        }
    }
}