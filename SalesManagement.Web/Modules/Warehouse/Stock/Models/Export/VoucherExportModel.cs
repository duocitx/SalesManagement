using Settings;
using System;
using System.Collections.Generic;
using Warehouses.Models;

namespace Stock.Models
{
    public class VoucherExportModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int Type { get; set; }
        public string Barcode { get; set; }

        public ICompany Company { get; set; }

        public string Invoice { get; set; }
        public DateTime CreatedTime { get; set; }
        public PersonModel Person { get; set; }
        public PersonModel Staff { get; set; }
        public WarehouseModel Warehouse { get; set; }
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

        public long PreviousDebt { get; set; }
        public long TotalAmountWithDebt { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }

        public bool Payed { get; set; }
        public bool AllowModify => !(Payed || Approved);
        public IList<VoucherExportItemModel> Details { get; set; }
    }
}
