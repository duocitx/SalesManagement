using Settings;
using System;
using System.Collections.Generic;

namespace Dashboard.Models
{
    public class DashboardViewModel
    {
        public ICompany Company { get; set; }

        public SalesByMonthDataViewModel Summary { get; set; }

        /// <summary>
        /// 0: View by Month
        /// 1: View by day
        /// 2: View by year
        /// </summary>
        public int ChartType { get; set; }
        public DateTime? Date { get; set; }
        public ChartDataViewModel Charts { get; set; }

        public IList<WarehouseSummaryViewModel> Warehouses { get; set; }
    }
}
