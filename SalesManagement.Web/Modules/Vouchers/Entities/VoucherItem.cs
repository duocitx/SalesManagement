using DSoft.Data;

namespace Vouchers.Entities
{
    public class VoucherItem : IEntity, IAuditable
    {
        public string VoucherCode { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int Weight { get; set; }
        public long ImportUnitPrice { get; set; }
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
