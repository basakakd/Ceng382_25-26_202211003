namespace PixelEats.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public double TotalPrice { get; set; }

        public string Status { get; set; } = "Completed";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}