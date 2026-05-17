namespace PixelEats.Models
{
    public class District
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CityId { get; set; }

        public City? City { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}