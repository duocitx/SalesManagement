using DSoft.Data;
using System;
using Vouchers;

namespace Journal.Entities
{
    public class JournalBook : BaseEntity, IAuditable
    {
        public string VoucherCode { get; set; }
        public DateTime VoucherTime { get; set; }
        public VoucherType VoucherType { get; set; }
        public string AccountCode { get; set; }
        public string CorrespondingAccountCode { get; set; }
        public string Note { get; set; }
        public long Credit { get; set; }
        public long Debt { get; set; }
        public string PersonCode { get; set; }
        public string WarehouseCode { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
