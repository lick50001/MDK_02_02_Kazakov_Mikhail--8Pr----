using System.Collections.Generic;

namespace WeatherApp.Models
{
    public class DayWeather
    {
        public string DayNumber { get; set; }
        public string MonthAndLabel { get; set; }
        public string UvText { get; set; }
        public List<PeriodWeather> Periods { get; set; } = new List<PeriodWeather>();
    }

    public class PeriodWeather
    {
        public string DateTimeLabel { get; set; }
        public string PeriodName { get; set; }
        public string TemperatureRange { get; set; }
        public string Condition { get; set; }
        public string Pressure { get; set; }
        public string Humidity { get; set; }
        public string Wind { get; set; }
        public string FeelsLike { get; set; }
    }
}
