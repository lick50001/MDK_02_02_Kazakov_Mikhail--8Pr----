using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new WeatherService();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadWeatherAsync();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadWeatherAsync();
        }

        private async Task LoadWeatherAsync()
        {
            try
            {
                RefreshButton.IsEnabled = false;
                StatusText.Text = "Обновление данных...";

                List<DayWeather> days = await _weatherService.GetForecastAsync();
                ForecastItemsControl.ItemsSource = days;

                StatusText.Text = $"Обновлено: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка загрузки данных";
                MessageBox.Show($"Не удалось получить данные о погоде: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                RefreshButton.IsEnabled = true;
            }
        }
    }
}
