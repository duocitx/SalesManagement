namespace Dashboard.Models
{
    public class WarehouseSummaryViewModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        /// <summary>
        /// Công nợ công ty
        /// </summary>
        public long CompanyDebt { get; set; }
        /// <summary>
        /// Chi phí vận chuyển
        /// </summary>
        public long Cost { get; set; }
        /// <summary>
        /// Công nợ khách hàng
        /// </summary>
        public long CustomerCredit { get; set; }
        /// <summary>
        /// Tồn kho
        /// </summary>
        public long Inventory { get; set; }
        /// <summary>
        /// Số tiền bán ra trong ngày
        /// </summary>
        public long TotalSell { get; set; }
        /// <summary>
        /// Số tiền thu theo tk ngân hàng
        /// </summary>
        public long TotalBank { get; set; }
        /// <summary>
        /// Số tiền thu bằng tiền mặt
        /// </summary>
        public long TotalCrash { get; set; }
        /// <summary>
        /// Số tiền đã chuyển khoản
        /// </summary>
        public long TotalTransfer { get; set; }
        /// <summary>
        /// Quỹ kế toán
        /// </summary>
        public long TotalRemain { get; set; }
        /// <summary>
        /// Doanh thu
        /// </summary>
        public long Total { get; set; }
    }
}
