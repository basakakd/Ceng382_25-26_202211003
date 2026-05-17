namespace PixelEats.Models
{
    public class CartItem
    {
        public int MenuItemId { get; set; }

        public string Name { get; set; } = string.Empty;

        public double Price { get; set; }

        public int Quantity { get; set; } = 1;

        public string Customization { get; set; } = "Standard";

        public double CustomizationPrice { get; set; }

        public double LineTotal => (Price + CustomizationPrice) * Quantity;
    }
}