namespace Stock.Models
{
    public class ProductTransferModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public int Weight { get; set; }
        public long UnitPrice { get; set; }
        public string Unit { get; set; }

        public int Inventory { get; set; }
    }
}
