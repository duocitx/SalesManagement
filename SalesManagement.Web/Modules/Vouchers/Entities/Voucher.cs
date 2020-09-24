using DSoft.Data;
using System;

namespace Vouchers.Entities
{
    public class Voucher : BaseEntity, IAuditable
    {
        public string Code { get; set; }
        public VoucherType Type { get; set; }
        public PaymentType PaymentType { get; set; }

        public string CreditAccountCode { get; set; }
        public string DebtAccountCode { get; set; }
        public DateTime CreatedTime { get; set; }
        public string PersonCode { get; set; }
        public string StaffCode { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseCode2 { get; set; }
        public long UnitCost { get; set; }
        public string Note { get; set; }

        public int TotalQuantity { get; set; }
        public int TotalWeight { get; set; }
        public long TotalPrice { get; set; }
        public long TotalCost { get; set; }
        public long TotalSaleOff { get; set; }
        public long TotalDiscount { get; set; }
        public long TotalAmount { get; set; }

        public bool Approved { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
