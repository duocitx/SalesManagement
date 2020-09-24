using Report.Models;
using System;
using System.Collections.Generic;

namespace Report.Services
{
    public interface IInventoryReportService
    {
        IList<Inventory> GetInventory(string warehouseCode, DateTime? fromDate, DateTime? toDate);
    }
}
