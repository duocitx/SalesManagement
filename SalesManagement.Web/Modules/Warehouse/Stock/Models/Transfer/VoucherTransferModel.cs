using System;
using System.Collections.Generic;
using Warehouses.Models;

namespace Stock.Models
{
    public class VoucherTransferModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int Type { get; set; }

        public string Invoice { get; set; }
        public DateTime CreatedTime { get; set; }
        public WarehouseModel FromWarehouse { get; set; }
        public WarehouseModel ToWarehouse { get; set; }
        public long UnitCost { get; set; }
        public string Note { get; set; }

        public int TotalQuantity { get; set; }
        public int TotalWeight { get; set; }
        public long TotalPrice { get; set; }
        public long TotalCost { get; set; }
        public long TotalSaleOff { get; set; }
        public long TotalDiscount { get; set; }
        public long TotalAmount { get; set; }
        public bool Approved { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }

        public bool AllowModify => !Approved;
        public IList<VoucherTransferItemModel> Details { get; set; }
    }
}
