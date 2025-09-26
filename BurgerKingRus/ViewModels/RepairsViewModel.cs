using BurgerKingRus.Models;
using BurgerKingRus.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace BurgerKingRus.ViewModels
{
    public class RepairsViewModel : INotifyPropertyChanged
    {
        private readonly IRepairService _repairService;
        private RepairRequest _newRepairRequest;
        private string _selectedStatus = "Все статусы";
        private bool _isAddingNew = false;
        private string _searchText = string.Empty;
        private ICollectionView _repairsView;

        public RepairsViewModel()
        {
            _repairService = new RepairService();
            _newRepairRequest = new RepairRequest();
            RepairRequests = new ObservableCollection<RepairRequest>();
            _repairsView = CollectionViewSource.GetDefaultView(RepairRequests);
            _repairsView.Filter = FilterRepairs;

            LoadRepairsCommand = new RelayCommand(async _ => await LoadRepairs());
            FilterCommand = new RelayCommand(_ => RefreshFilter());
            AddRepairCommand = new RelayCommand(_ => StartAdding(), _ => !IsAddingNew);
            SaveRepairCommand = new RelayCommand(async _ => await SaveRepair(), _ => NewRepairRequest.IsValid);
            CancelAddCommand = new RelayCommand(_ => CancelAdding());
            UpdateStatusCommand = new RelayCommand(async param => await UpdateStatus(param));

            _ = LoadRepairs();
        }

        public ObservableCollection<RepairRequest> RepairRequests { get; }

        public RepairRequest NewRepairRequest
        {
            get => _newRepairRequest;
            set
            {
                _newRepairRequest = value;
                OnPropertyChanged(nameof(NewRepairRequest));
            }
        }

        public bool IsAddingNew
        {
            get => _isAddingNew;
            set
            {
                _isAddingNew = value;
                OnPropertyChanged(nameof(IsAddingNew));
                OnPropertyChanged(nameof(IsNotAddingNew));
                OnPropertyChanged(nameof(FormVisibility));
                OnPropertyChanged(nameof(ListVisibility));
            }
        }

        public bool IsNotAddingNew => !IsAddingNew;
        public Visibility FormVisibility => IsAddingNew ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ListVisibility => IsAddingNew ? Visibility.Collapsed : Visibility.Visible;

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged(nameof(SelectedStatus));
                RefreshFilter();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                RefreshFilter();
            }
        }

        public string[] StatusFilters => new[] { "Все статусы", "New", "InProgress", "Completed", "Cancelled" };
        public string[] PriorityOptions => new[] { "Low", "Medium", "High", "Critical" };

        public ICommand LoadRepairsCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand AddRepairCommand { get; }
        public ICommand SaveRepairCommand { get; }
        public ICommand CancelAddCommand { get; }
        public ICommand UpdateStatusCommand { get; }

        public int RepairsCount => RepairRequests.Count;
        public int FilteredCount => _repairsView.Cast<object>().Count();
        public string Title => $"Заявки на ремонт ({FilteredCount})";

        private bool FilterRepairs(object obj)
        {
            if (obj is not RepairRequest repair) return false;

            var statusMatch = SelectedStatus == "Все статусы" || repair.Status == SelectedStatus;
            var searchMatch = string.IsNullOrEmpty(SearchText) ||
                             repair.EquipmentName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                             repair.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                             repair.RequestedBy.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

            return statusMatch && searchMatch;
        }

        private void RefreshFilter()
        {
            _repairsView.Refresh();
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(FilteredCount));
        }

        private void StartAdding()
        {
            NewRepairRequest = new RepairRequest();
            IsAddingNew = true;
        }

        private void CancelAdding()
        {
            IsAddingNew = false;
            NewRepairRequest = new RepairRequest();
        }

        private async Task SaveRepair()
        {
            try
            {
                var success = await _repairService.AddRepairRequestAsync(NewRepairRequest);
                if (success)
                {
                    RepairRequests.Insert(0, NewRepairRequest);
                    CancelAdding();
                    RefreshFilter();

                    MessageBox.Show("Заявка успешно создана!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка при создании заявки", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заявки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task UpdateStatus(object parameter)
        {
            if (parameter is RepairRequest repair)
            {
                // Реализация изменения статуса
                var statuses = new[] { "New", "InProgress", "Completed", "Cancelled" };
                var currentIndex = Array.IndexOf(statuses, repair.Status);
                var nextIndex = (currentIndex + 1) % statuses.Length;

                repair.Status = statuses[nextIndex];

                var success = await _repairService.UpdateRepairRequestAsync(repair);
                if (!success)
                {
                    MessageBox.Show("Ошибка при обновлении статуса", "Ошибка");
                }
            }
        }

        private async Task LoadRepairs()
        {
            try
            {
                var repairs = await _repairService.GetRepairRequestsAsync();
                RepairRequests.Clear();
                foreach (var repair in repairs.OrderByDescending(r => r.RequestDate))
                {
                    RepairRequests.Add(repair);
                }
                RefreshFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}