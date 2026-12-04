using System.Collections.Generic;

namespace WeatherApp.Models
{
    public class WeatherResponse
    {
        public HourlyData hourly { get; set; }
        public DailyData daily { get; set; }
    }

    public class HourlyData
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<int> relative_humidity_2m { get; set; }
        public List<double> apparent_temperature { get; set; }
        public List<double> pressure_msl { get; set; }
        public List<int> weather_code { get; set; }
        public List<double> wind_speed_10m { get; set; }
        public List<double> wind_direction_10m { get; set; }
    }

    public class DailyData
    {
        public List<string> time { get; set; }
        public List<double> uv_index_max { get; set; }
    }
}
