using System;
using System.Collections.Generic;

namespace Journal.Models
{
    public class SearchModel
    {
        public string Voucher { get; set; }
        public string Account { get; set; }
        public string Person { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }

        public long Credit { get; set; }
        public long Debt { get; set; }

        public IList<JournalBookModel> Items { get; set; }
    }
}
