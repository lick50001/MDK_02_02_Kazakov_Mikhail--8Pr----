namespace WeatherApp.Models
{
    public class WeatherRecord
    {
        public string DateTime { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public double Humidity { get; set; }
    }
}
