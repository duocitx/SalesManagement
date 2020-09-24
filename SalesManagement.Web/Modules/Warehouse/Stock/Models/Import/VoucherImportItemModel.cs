namespace Stock.Models
{
    public class VoucherImportItemModel
    {
        public string VoucherCode { get; set; }
        public ProductImportModel Product { get; set; }
        public int Quantity { get; set; }
        public int Weight { get; set; }
        public long UnitPrice { get; set; }
        public long Price { get; set; }
        public long UnitSaleOff { get; set; }
        public long SaleOff { get; set; }
        public long UnitDiscount { get; set; }
        public long Discount { get; set; }
        public long Cost { get; set; }
        public long Amount { get; set; }
    }
}
