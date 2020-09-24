using System.Collections.Generic;

namespace Report.Models.Sale
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string FullName { get; set; }

        public int Weight { get; set; }
        public long Amount { get; set; }

        public IList<ProductViewModel> Items { get; set; } = new List<ProductViewModel>();
    }
}
