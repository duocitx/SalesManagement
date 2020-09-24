namespace Stock.Models
{
    public class InventoryInStock
    {
        public string Id => $"{Code}x{ImportUnitPrice}";

        public string Code { get; set; }
        public string Title { get; set; }
        public int Weight { get; set; }
        public double ImportUnitPrice { get; set; }
        public double UnitPrice { get; set; }
        public string Unit { get; set; }

        public int Inventory { get; set; }
    }
}
