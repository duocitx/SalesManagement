namespace Dashboard.Models
{
    public class SalesByMonthDataViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public ChartDataViewModel Buy { get; set; }
        public ChartDataViewModel BuyWeight { get; set; }
        public ChartDataViewModel Sell { get; set; }
        public ChartDataViewModel SellWeight { get; set; }

        public long TotalSellAmount { get; set; }
        public long TotalSellWeight { get; set; }
        public long TotalBuyAmount { get; set; }
        public long TotalBuyWeight { get; set; }
    }
}
