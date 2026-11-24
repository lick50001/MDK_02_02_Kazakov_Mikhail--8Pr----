using System.Windows;
using WeatherApp.ViewModels;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;
            Loaded += async (s, e) => await _viewModel.SearchAsync();
        }
    }
}
