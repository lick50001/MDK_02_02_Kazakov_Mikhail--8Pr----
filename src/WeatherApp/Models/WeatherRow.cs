using System;
using System.Globalization;

namespace WeatherApp.Models
{
    /// <summary>Строка таблицы погоды: дата и время, температура, давление, влажность.</summary>
    public class WeatherRow
    {
        private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

        public DateTime Time { get; set; }

        /// <summary>Температура воздуха на высоте 2 м, °C.</summary>
        public double Temperature { get; set; }

        /// <summary>Давление на поверхности, гПа.</summary>
        public double PressureHpa { get; set; }

        /// <summary>Относительная влажность, %.</summary>
        public double Humidity { get; set; }

        /// <summary>Давление в мм рт. ст. (1 гПа = 0,750062 мм рт. ст.).</summary>
        public double PressureMmHg => Math.Round(PressureHpa * 0.750062, 1);

        public string TimeText => Time.ToString("dd.MM.yyyy HH:mm", Ru);

        public string TemperatureText => double.IsNaN(Temperature) ? "—"
            : Temperature.ToString("+0.0;-0.0;0.0", Ru) + " °C";

        public string PressureText => double.IsNaN(PressureHpa) ? "—"
            : PressureMmHg.ToString("0.0", Ru) + " мм рт. ст.";

        public string HumidityText => double.IsNaN(Humidity) ? "—"
            : Humidity.ToString("0", Ru) + " %";
    }
}
