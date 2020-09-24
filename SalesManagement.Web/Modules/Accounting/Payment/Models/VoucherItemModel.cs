namespace Payment.Models
{
    public class VoucherItemModel
    {
        public string VoucherCode { get; set; }
        public string Invoice { get; set; }
        public long Amount { get; set; }
        public Vouchers.Entities.Payment Payment { get; set; }
    }
}
