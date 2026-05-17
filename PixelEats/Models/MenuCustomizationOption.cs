namespace PixelEats.Models
{
    public class MenuCustomizationOption
    {
        public int Id { get; set; }

        public int MenuItemId { get; set; }

        public MenuItem? MenuItem { get; set; }

        public string OptionName { get; set; } = string.Empty;

        public double ExtraPrice { get; set; }
    }
}