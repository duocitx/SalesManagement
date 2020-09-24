using DSoft.Data;
using System;

namespace Stock.Entities
{
    public class Stock : BaseEntity, IAuditable
    {
        public string VoucherCode { get; set; }
        public string WarehouseCode { get; set; }
        public string ProductCode { get; set; }
        public int Type { get; set; }
        public int Quantity { get; set; }
        public long ImportUnitPrice { get; set; }
        public long UnitPrice { get; set; }
        public long Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
