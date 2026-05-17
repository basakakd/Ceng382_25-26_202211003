namespace PixelEats.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int MenuItemId { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public string CatererName { get; set; } = string.Empty;

        public int MenuItemRating { get; set; }

        public int CatererRating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}