using System;

namespace TransferMoney.Models
{
    public class VoucherModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int Type { get; set; }
        public DateTime CreatedTime { get; set; }
        public string Note { get; set; }
        public string DebtAccountCode { get; set; }
        public string CreditAccountCode { get; set; }

        public long TotalAmount { get; set; }
        public bool Approved { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
