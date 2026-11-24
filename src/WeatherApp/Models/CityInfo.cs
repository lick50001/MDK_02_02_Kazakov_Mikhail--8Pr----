namespace WeatherApp.Models
{
    /// <summary>Населённый пункт, найденный через API геокодирования.</summary>
    public class CityInfo
    {
        public string Name { get; set; } = "";
        public string Country { get; set; } = "";
        public string Admin1 { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string Display
        {
            get
            {
                string region = string.IsNullOrWhiteSpace(Admin1) ? "" : ", " + Admin1;
                string country = string.IsNullOrWhiteSpace(Country) ? "" : " (" + Country + ")";
                return Name + region + country + $"  [{Latitude:0.00}; {Longitude:0.00}]";
            }
        }

        /// <summary>Ключ кэша: координаты округляются примерно до 1 км.</summary>
        public string CacheKey => $"{Latitude:0.00};{Longitude:0.00}";

        public override string ToString() => Display;
    }
}
