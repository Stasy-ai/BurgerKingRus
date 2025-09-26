using BurgerKingRus.Models;
using BurgerKingRus.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BurgerKingRus.ViewModels
{
    public class ScheduleViewModel : INotifyPropertyChanged
    {
        private readonly IScheduleService _scheduleService;
        private readonly IEmployeeService _employeeService;
        private readonly IScheduleExportService _scheduleExportService;

        private ObservableCollection<Schedule> _schedules;
        private ObservableCollection<Employee> _employees;
        private Schedule _selectedSchedule;
        private Schedule _newSchedule;
        private string _searchText;
        private bool _isEditMode;

        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set { _schedules = value; OnPropertyChanged(nameof(Schedules)); }
        }

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set { _employees = value; OnPropertyChanged(nameof(Employees)); }
        }

        public Schedule SelectedSchedule
        {
            get => _selectedSchedule;
            set { _selectedSchedule = value; OnPropertyChanged(nameof(SelectedSchedule)); }
        }

        public Schedule NewSchedule
        {
            get => _newSchedule;
            set { _newSchedule = value; OnPropertyChanged(nameof(NewSchedule)); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set { _isEditMode = value; OnPropertyChanged(nameof(IsEditMode)); }
        }

        private DateTime _startDate = DateTime.Now.AddDays(-7);
        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(nameof(StartDate)); }
        }

        private DateTime _endDate = DateTime.Now;
        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(nameof(EndDate)); }
        }

        // Команды
        public ICommand GenerateScheduleCommand { get; }
        public ICommand AddScheduleCommand { get; }
        public ICommand EditScheduleCommand { get; }
        public ICommand DeleteScheduleCommand { get; }
        public ICommand SaveScheduleCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ExportToExcelCommand { get; }

        public ScheduleViewModel()
        {
            _scheduleService = new ScheduleService();
            _employeeService = new EmployeeService();
            _scheduleExportService = new ScheduleExportService();

            Schedules = new ObservableCollection<Schedule>();
            Employees = new ObservableCollection<Employee>();
            NewSchedule = new Schedule { WorkDate = DateTime.Now, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0) };

            // Инициализация команд
            GenerateScheduleCommand = new RelayCommand(async _ => await GenerateSchedule());
            AddScheduleCommand = new RelayCommand(async _ => await AddSchedule());
            EditScheduleCommand = new RelayCommand(_ => EditSchedule(), _ => CanEditDelete());
            DeleteScheduleCommand = new RelayCommand(async _ => await DeleteSchedule(), _ => CanEditDelete());
            SaveScheduleCommand = new RelayCommand(async _ => await SaveSchedule());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            SearchCommand = new RelayCommand(async _ => await SearchSchedules());
            ExportToExcelCommand = new RelayCommand(_ => ExportToExcel());

            LoadEmployees();
            _ = GenerateSchedule();
        }

        private async Task GenerateSchedule()
        {
            try
            {
                var schedules = await _scheduleService.GetSchedulesAsync(StartDate, EndDate);
                Schedules = new ObservableCollection<Schedule>(schedules);

                MessageBox.Show($"Расписание загружено за период с {StartDate:dd.MM.yyyy} по {EndDate:dd.MM.yyyy}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AddSchedule()
        {
            try
            {
                if (NewSchedule.EmployeeId == 0)
                {
                    MessageBox.Show("Выберите сотрудника", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем выбранного сотрудника
                var selectedEmployee = Employees.FirstOrDefault(e => e.Id == NewSchedule.EmployeeId);
                if (selectedEmployee == null)
                {
                    MessageBox.Show("Выбранный сотрудник не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var scheduleToAdd = new Schedule
                {
                    EmployeeId = NewSchedule.EmployeeId,
                    Employee = selectedEmployee, // Устанавливаем ссылку на сотрудника
                    WorkDate = NewSchedule.WorkDate,
                    StartTime = NewSchedule.StartTime,
                    EndTime = NewSchedule.EndTime,
                    ShiftType = NewSchedule.ShiftType ?? "Day"
                };

                var hasConflict = await _scheduleService.HasScheduleConflictAsync(
                    scheduleToAdd.EmployeeId, scheduleToAdd.WorkDate);

                if (hasConflict)
                {
                    MessageBox.Show("У сотрудника уже есть смена на эту дату", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                await _scheduleService.AddScheduleAsync(scheduleToAdd);

                // После сохранения перезагружаем данные из БД чтобы получить полные данные
                await GenerateSchedule();

                // Сбрасываем форму
                NewSchedule = new Schedule
                {
                    WorkDate = DateTime.Now,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),
                    ShiftType = "Day"
                };

                MessageBox.Show("Смена добавлена успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при добавлении смены: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $"\nВнутренняя ошибка: {ex.InnerException.Message}";
                }

                MessageBox.Show(errorMessage, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditSchedule()
        {
            if (SelectedSchedule != null)
            {
                NewSchedule = new Schedule
                {
                    Id = SelectedSchedule.Id,
                    EmployeeId = SelectedSchedule.EmployeeId,
                    WorkDate = SelectedSchedule.WorkDate,
                    StartTime = SelectedSchedule.StartTime,
                    EndTime = SelectedSchedule.EndTime,
                    ShiftType = SelectedSchedule.ShiftType
                };
                IsEditMode = true;
            }
        }

        private async Task SaveSchedule()
        {
            if (SelectedSchedule != null && NewSchedule != null)
            {
                try
                {
                    await _scheduleService.UpdateScheduleAsync(NewSchedule);

                    var index = Schedules.IndexOf(SelectedSchedule);
                    if (index != -1)
                    {
                        Schedules[index] = NewSchedule;
                    }

                    IsEditMode = false;
                    NewSchedule = new Schedule { WorkDate = DateTime.Now, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0) };

                    MessageBox.Show("Изменения сохранены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task DeleteSchedule()
        {
            if (SelectedSchedule != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить эту смену?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _scheduleService.DeleteScheduleAsync(SelectedSchedule.Id);
                        Schedules.Remove(SelectedSchedule);

                        MessageBox.Show("Смена удалена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void CancelEdit()
        {
            IsEditMode = false;
            NewSchedule = new Schedule { WorkDate = DateTime.Now, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0) };
        }

        private async Task SearchSchedules()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await GenerateSchedule();
                return;
            }

            try
            {
                var filteredSchedules = await _scheduleService.SearchSchedulesAsync(SearchText, StartDate, EndDate);
                Schedules = new ObservableCollection<Schedule>(filteredSchedules);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToExcel()
        {
            try
            {
                _scheduleExportService.ExportSchedules(Schedules.ToList(), StartDate, EndDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadEmployees()
        {
            try
            {
                var employees = await _employeeService.GetEmployeesAsync();
                var activeEmployees = employees.Where(e => e.IsActive).ToList();
                Employees = new ObservableCollection<Employee>(activeEmployees);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanEditDelete() => SelectedSchedule != null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}