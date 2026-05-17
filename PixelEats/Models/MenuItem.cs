namespace PixelEats.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public double Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public string CatererName { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;
    }
}