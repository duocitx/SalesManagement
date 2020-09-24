using System;
using System.Collections.Generic;

namespace Report.Models.Sale
{
    public class SaleReportViewModel
    {
        public IList<PersonModel> Staffs { get; set; }
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public bool Export { get; set; }

        public int Weight { get; set; }
        public long Amount { get; set; }

        public IList<StaffViewModel> Items { get; set; } = new List<StaffViewModel>();
    }
}
