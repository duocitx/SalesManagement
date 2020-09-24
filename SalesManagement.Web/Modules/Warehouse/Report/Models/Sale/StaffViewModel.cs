using System.Collections.Generic;

namespace Report.Models.Sale
{
    public class StaffViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string FullName { get; set; }

        public int Weight { get; set; }
        public long Amount { get; set; }

        public IList<CustomerViewModel> Items { get; set; } = new List<CustomerViewModel>();
    }
}
