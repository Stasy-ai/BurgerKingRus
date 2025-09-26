using BurgerKingRus.Models;
using BurgerKingRus.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BurgerKingRus.ViewModels
{
    public class StopListViewModel : INotifyPropertyChanged
    {
        private readonly IStopListService _stopListService;
        private ObservableCollection<StopList> _stopListItems;
        private ObservableCollection<Product> _availableProducts;
        private string _serviceFilter = "All";
        private Product _selectedProduct;
        private string _reason;
        private string _selectedServiceType = "All";

        public StopListViewModel()
        {
            _stopListService = new StopListService();
            _stopListItems = new ObservableCollection<StopList>();
            _availableProducts = new ObservableCollection<Product>();

            LoadDataCommand = new RelayCommand(async _ => await LoadData());
            AddToStopListCommand = new RelayCommand(_ => AddToStopList());
            RemoveFromStopListCommand = new RelayCommand(RemoveFromStopList);

            _ = LoadData();
        }

        // Существующие свойства остаются без изменений
        public ObservableCollection<StopList> StopListItems
        {
            get => _stopListItems;
            set
            {
                _stopListItems = value;
                OnPropertyChanged(nameof(StopListItems));
                OnPropertyChanged(nameof(StopListCount));
            }
        }

        public ObservableCollection<Product> AvailableProducts
        {
            get => _availableProducts;
            set
            {
                _availableProducts = value;
                OnPropertyChanged(nameof(AvailableProducts));
                OnPropertyChanged(nameof(AvailableProductsCount));
            }
        }

        public string ServiceFilter
        {
            get => _serviceFilter;
            set
            {
                _serviceFilter = value;
                OnPropertyChanged(nameof(ServiceFilter));
                OnPropertyChanged(nameof(FilteredStopListItems));
            }
        }

        // Новые свойства для добавления в стоп-лист
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
                OnPropertyChanged(nameof(CanAddToStopList));
            }
        }

        public string Reason
        {
            get => _reason;
            set
            {
                _reason = value;
                OnPropertyChanged(nameof(Reason));
                OnPropertyChanged(nameof(CanAddToStopList));
            }
        }

        public string SelectedServiceType
        {
            get => _selectedServiceType;
            set
            {
                _selectedServiceType = value;
                OnPropertyChanged(nameof(SelectedServiceType));
                OnPropertyChanged(nameof(CanAddToStopList));
            }
        }

        public bool CanAddToStopList => SelectedProduct != null &&
                                       !string.IsNullOrWhiteSpace(Reason) &&
                                       SelectedServiceType != "All";

        public string[] ServiceTypes => new[] { "All", "Delivery", "Restaurant", "DriveThru" };

        public ObservableCollection<StopList> FilteredStopListItems
        {
            get
            {
                if (ServiceFilter == "All")
                    return StopListItems;

                var filtered = new ObservableCollection<StopList>(
                    StopListItems.Where(sl => sl.ServiceType == ServiceFilter)
                );
                return filtered;
            }
        }

        public ICommand LoadDataCommand { get; }
        public ICommand AddToStopListCommand { get; }
        public ICommand RemoveFromStopListCommand { get; }

        public int StopListCount => FilteredStopListItems.Count;
        public int AvailableProductsCount => AvailableProducts.Count;
        public string Title => $"Стоп-лист (Активных: {StopListCount})";

        private async Task LoadData()
        {
            try
            {
                var stopList = await _stopListService.GetStopListAsync();
                var availableProducts = await _stopListService.GetAvailableProductsAsync();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    StopListItems.Clear();
                    foreach (var item in stopList)
                    {
                        StopListItems.Add(item);
                    }

                    AvailableProducts.Clear();
                    foreach (var product in availableProducts)
                    {
                        AvailableProducts.Add(product);
                    }
                });
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки стоп-листа: {ex.Message}", "Ошибка");
            }
        }

        private async void AddToStopList()
        {
            if (!CanAddToStopList)
            {
                MessageBox.Show("Пожалуйста, выберите продукт, укажите причину и тип сервиса", "Внимание");
                return;
            }

            try
            {
                var result = MessageBox.Show($"Добавить {SelectedProduct.Name} в стоп-лист?\nПричина: {Reason}\nСервис: {SelectedServiceType}",
                                           "Подтверждение добавления",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var stopItem = new StopList
                    {
                        ProductId = SelectedProduct.Id,
                        Reason = Reason,
                        ServiceType = SelectedServiceType,
                        StartDate = DateTime.Now,
                        EndDate = null // Явно указываем null
                    };

                    var success = await _stopListService.AddToStopListAsync(stopItem);

                    if (success)
                    {
                        MessageBox.Show("Продукт успешно добавлен в стоп-лист", "Успех");
                        // Сброс формы
                        SelectedProduct = null;
                        Reason = "";
                        SelectedServiceType = "All";
                        // Обновление данных
                        await LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении в стоп-лист", "Ошибка");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}\n\nПодробности: {ex.InnerException?.Message}", "Ошибка");
            }
        }

        private async void RemoveFromStopList(object parameter)
        {
            if (parameter is StopList stopItem)
            {
                var result = MessageBox.Show($"Убрать {stopItem.Product?.Name} из стоп-листа?", "Подтверждение",
                                           MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    await _stopListService.RemoveFromStopListAsync(stopItem.Id);
                    await LoadData();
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