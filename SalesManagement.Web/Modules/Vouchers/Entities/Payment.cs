using DSoft.Data;
using System;

namespace Vouchers.Entities
{
    public class Payment : BaseEntity, IAuditable
    {
        public PaymentType Type { get; set; }
        public string VoucherCode { get; set; }
        public DateTime VoucherTime { get; set; }
        public string PersonCode { get; set; }
        public long Total { get; set; }
        public long Payed { get; set; }
        public long Remain => Total - Payed;

        public DateTime CreatedAt { get; set; }
    }
}
