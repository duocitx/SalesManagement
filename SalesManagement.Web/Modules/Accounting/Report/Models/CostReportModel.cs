using System;
using System.Collections.Generic;
using Vouchers;
using Warehouses.Models;

namespace Report.Models
{
    public class CostReportModel
    {
        public WarehouseModel Warehouse { get; set; }
        public DateTime Month { get; set; }
        public bool Export { get; set; }
        public IList<CostModel> Items { get; set; } = new List<CostModel>();
        public PaymentTypeOption PaymentType { get; set; }
    }

    public class CostModel
    {
        public DateTime Time { get; set; }
        public string VoucherCode { get; set; }
        public string Note { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }
        public string Remark { get; set; }
    }
}
