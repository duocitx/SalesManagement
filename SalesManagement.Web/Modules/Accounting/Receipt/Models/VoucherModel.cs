using System;
using System.Collections.Generic;

namespace Receipt.Models
{
    public class VoucherModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int Type { get; set; }
        public int PaymentType { get; set; }
        public DateTime CreatedTime { get; set; }
        public string Note { get; set; }
        public string DebtAccountCode { get; set; }

        public PersonModel Person { get; set; }
        public long TotalAmount { get; set; }
        public bool Approved { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }

        public IList<VoucherItemModel> Details { get; set; }
        public string PaymentTypeTitle { get; internal set; }
    }
}
