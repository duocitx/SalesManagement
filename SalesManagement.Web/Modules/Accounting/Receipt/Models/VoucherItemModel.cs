using Vouchers.Entities;

namespace Receipt.Models
{
    public class VoucherItemModel
    {
        public string VoucherCode { get; set; }
        public string Invoice { get; set; }
        public long Amount { get; set; }
        public Payment Payment { get; set; }
    }
}
