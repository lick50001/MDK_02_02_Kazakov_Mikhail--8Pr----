using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.ViewModels
{
    /// <summary>
    /// ViewModel главного окна: поиск города, таблица погоды, обновление по требованию,
    /// управление промежуточным хранением и отображение суточного лимита запросов.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly WeatherService _service = new WeatherService();

        private string _cityQuery = "Пермь";
        private string _statusText = "Введите название города и нажмите «Найти город».";
        private CityInfo _selectedCity;
        private bool _isBusy;
        private bool _forceRefresh;

        public ObservableCollection<WeatherRow> Rows { get; } = new ObservableCollection<WeatherRow>();
        public ObservableCollection<CityInfo> Cities { get; } = new ObservableCollection<CityInfo>();

        public string CityQuery
        {
            get => _cityQuery;
            set => Set(ref _cityQuery, value);
        }

        public CityInfo SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (Set(ref _selectedCity, value))
                    OnPropertyChanged(nameof(CityTitle));
            }
        }

        /// <summary>Принудительное обращение к API в обход кэша.</summary>
        public bool ForceRefresh
        {
            get => _forceRefresh;
            set => Set(ref _forceRefresh, value);
        }

        public string CityTitle => SelectedCity == null ? "город не выбран" : SelectedCity.Display;

        public string StatusText
        {
            get => _statusText;
            set => Set(ref _statusText, value);
        }

        public string RequestsText =>
            $"Обращений к API сегодня: {_service.RequestsToday} из {AppConfig.DailyRequestLimit}. " +
            $"Время жизни кэша: {AppConfig.CacheLifetimeMinutes} мин.";

        public bool IsBusy
        {
            get => _isBusy;
            set => Set(ref _isBusy, value);
        }

        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ClearCacheCommand { get; }

        public MainViewModel()
        {
            SearchCommand = new RelayCommand(async () => await SearchAsync(), () => !IsBusy);
            RefreshCommand = new RelayCommand(async () => await LoadAsync(), () => !IsBusy && SelectedCity != null);
            ClearCacheCommand = new RelayCommand(ClearCache, () => !IsBusy);
        }

        /// <summary>Поиск города через API определения координат по адресу.</summary>
        public async Task SearchAsync()
        {
            try
            {
                IsBusy = true;
                StatusText = "Поиск населённого пункта...";

                var cities = await _service.SearchCitiesAsync(CityQuery);

                Cities.Clear();
                foreach (CityInfo city in cities)
                    Cities.Add(city);

                if (Cities.Count == 0)
                {
                    SelectedCity = null;
                    StatusText = $"По запросу «{CityQuery}» ничего не найдено.";
                    return;
                }

                SelectedCity = Cities[0];
                await LoadAsync();
            }
            catch (Exception ex)
            {
                StatusText = "Ошибка поиска города.";
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
                OnPropertyChanged(nameof(RequestsText));
            }
        }

        /// <summary>Загрузка погоды: из кэша (БД) либо из API — в зависимости от свежести данных.</summary>
        public async Task LoadAsync()
        {
            if (SelectedCity == null)
            {
                StatusText = "Сначала выберите населённый пункт.";
                return;
            }

            try
            {
                IsBusy = true;
                StatusText = ForceRefresh ? "Принудительный запрос к API..." : "Проверка кэша и загрузка данных...";

                WeatherResult result = await _service.GetWeatherAsync(SelectedCity, ForceRefresh);

                Rows.Clear();
                foreach (WeatherRow row in result.Rows)
                    Rows.Add(row);

                StatusText = $"{SelectedCity.Name} — источник: {result.Source}. {result.Message} " +
                             $"Данные актуальны на: {result.FetchedAt:dd.MM.yyyy HH:mm:ss}";
            }
            catch (Exception ex)
            {
                StatusText = "Ошибка загрузки данных.";
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
                OnPropertyChanged(nameof(RequestsText));
            }
        }

        private void ClearCache()
        {
            try
            {
                _service.ClearCache();
                StatusText = "Промежуточное хранилище очищено. Следующее обновление обратится к API.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
