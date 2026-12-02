using System;
using System.Threading.Tasks;
using System.Windows;
using WeatherApp.Services;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new WeatherService();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadWeatherAsync();
        }


        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadWeatherAsync();
        }

        private async Task LoadWeatherAsync()
        {
            string city = CityTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show("Введите название города.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                RefreshButton.IsEnabled = false;
                StatusTextBlock.Text = "Загрузка данных о погоде...";

                var (records, cityName) = await _weatherService.GetWeatherByCityAsync(city);
                WeatherDataGrid.ItemsSource = records;
                StatusTextBlock.Text = $"Погода для города {cityName} обновлена в {DateTime.Now:HH:mm:ss}.";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Ошибка загрузки.";
                MessageBox.Show($"Не удалось получить данные о погоде: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                RefreshButton.IsEnabled = true;
            }
        }
    }
}
