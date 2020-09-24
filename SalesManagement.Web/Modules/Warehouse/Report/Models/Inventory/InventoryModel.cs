using Products.Models;
using System.Collections.Generic;

namespace Report.Models
{
    public class InventoryModel
    {
        public ProductModel Product { get; set; }

        public double TotalImportQuantity { get; set; }
        public double TotalImportAmount { get; set; }
        public double TotalExportQuantity { get; set; }
        public double TotalExportAmount { get; set; }
        public double TotalInventoryQuantity { get; set; }
        public double TotalInventoryAmount { get; set; }

        public IList<InventoryInfo> Items { get; set; }
    }
}
