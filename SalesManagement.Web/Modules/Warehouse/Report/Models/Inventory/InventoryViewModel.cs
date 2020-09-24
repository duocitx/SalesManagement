using System;
using System.Collections.Generic;
using Warehouses.Models;

namespace Report.Models
{
    public class InventoryViewModel
    {
        public WarehouseModel Warehouse { get; set; }
        public DateTime? FromTime { get; set; }
        public DateTime? ToTime { get; set; }
        public bool Export { get; set; }

        public InventorySummaryInfo Summary { get; set; } = new InventorySummaryInfo();

        public IList<InventoryModel> Items { get; set; } = new List<InventoryModel>();
    }
}
