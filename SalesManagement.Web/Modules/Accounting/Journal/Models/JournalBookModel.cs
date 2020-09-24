using System;

namespace Journal.Models
{
    public class JournalBookModel
    {
        public int Id { get; set; }
        public string VoucherCode { get; set; }
        public DateTime VoucherTime { get; set; }
        public int VoucherType { get; set; }
        public string AccountCode { get; set; }
        public string CorrespondingAccountCode { get; set; }
        public string Note { get; set; }
        public long Credit { get; set; }
        public long Debt { get; set; }
        public PersonModel Person { get; set; }
    }
}
