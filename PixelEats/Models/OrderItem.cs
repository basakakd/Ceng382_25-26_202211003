namespace PixelEats.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Order? Order { get; set; }

        public int MenuItemId { get; set; }

        public string MenuItemName { get; set; } = string.Empty;

        public double UnitPrice { get; set; }

        public int Quantity { get; set; }

        public string Customization { get; set; } = string.Empty;

        public double CustomizationPrice { get; set; }

        public double LineTotal { get; set; }
    }
}