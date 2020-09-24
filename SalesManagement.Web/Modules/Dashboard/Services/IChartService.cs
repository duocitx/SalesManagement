using Dashboard.Models;
using System.Collections.Generic;

namespace Dashboard.Services
{
    public interface IChartService
    {
        SalesByMonthDataViewModel GetSalesByYear(int year, int month);
        ChartDataViewModel GetWeightByMonth(int year, int warning);
        ChartDataViewModel GetWeightByDay(int year, int month, int warning);
        ChartDataViewModel GetWeightByYear(int warning);
        IList<WarehouseSummaryViewModel> GetWarehouseSummaries();
    }
}
