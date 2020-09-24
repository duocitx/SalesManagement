using Report.Models.Sale;
using System;
using System.Collections.Generic;

namespace Report.Services
{
    public interface ISaleReportService
    {
        IList<StaffViewModel> GetSaleReport(IEnumerable<string> staffCodes, DateTime? fromDate, DateTime? toDate);
    }
}
