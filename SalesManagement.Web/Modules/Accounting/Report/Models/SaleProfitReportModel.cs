using System;
using System.Collections.Generic;
using Warehouses.Models;

namespace Report.Models
{
    public class SaleProfitReportModel
    {
        public WarehouseModel Warehouse { get; set; }
        public DateTime Month { get; set; }
        public bool Export { get; set; }
        public IList<SaleProfitModel> Items { get; set; } = new List<SaleProfitModel>();
    }

    public class SaleProfitModel
    {
        public DateTime Time { get; set; }
        public string VoucherCode { get; set; }
        public string Note { get; set; }
        public int Weight { get; set; }
        public long BuyAmount { get; set; }
        public long SellAmount { get; set; }
        public string Remark { get; set; }
    }
}
