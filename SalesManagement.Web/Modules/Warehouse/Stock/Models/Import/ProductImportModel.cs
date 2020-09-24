namespace Stock.Models
{
    public class ProductImportModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public int Weight { get; set; }
        public string Unit { get; set; }
        public long SaleOff { get; set; }
        public long Discount { get; set; }
    }
}
