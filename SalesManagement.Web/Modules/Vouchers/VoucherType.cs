namespace Vouchers
{
    public enum VoucherType
    {
        None = 0,
        /// <summary>
        /// Phiếu nhập kho
        /// </summary>
        Import,
        /// <summary>
        /// Phiếu xuất kho
        /// </summary>
        Export,
        /// <summary>
        /// Phiếu thu tiền mặt
        /// </summary>
        CashReceipt,
        /// <summary>
        /// Phiếu chi tiền mặt
        /// </summary>
        CashPayment,
        /// <summary>
        /// Giấy báo có
        /// </summary>
        BankReceipt,
        /// <summary>
        /// Giấy báo nợ
        /// </summary>
        BankPayment,
        /// <summary>
        /// Điều chuyển tiền
        /// </summary>
        TransferMoney,
        /// <summary>
        /// Bán hàng bị trả lại
        /// </summary>
        Return,
        /// <summary>
        /// Điều chuyển kho
        /// </summary>
        Transfer
    }
}
