namespace Stock.Models
{
    public class VoucherTransferItemModel
    {
        public string VoucherCode { get; set; }
        public ProductTransferModel Product { get; set; }
        public int Quantity { get; set; }
        public int Weight { get; set; }
        public long ImportUnitPrice { get; set; }
        public long UnitPrice { get; set; }
        public long Price { get; set; }
        public long Cost { get; set; }
        public long Amount { get; set; }
    }
}
