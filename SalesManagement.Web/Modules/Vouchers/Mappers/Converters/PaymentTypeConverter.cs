using AutoMapper;

namespace Vouchers.Mappers.Converters
{
    public class PaymentTypeConverter : ITypeConverter<PaymentType, string>
    {
        public string Convert(PaymentType source, string destination, ResolutionContext context)
        {
            switch (source)
            {
                case PaymentType.PaymentBuy:
                    return "Buy-in payment";
                case PaymentType.PaymentCost:
                    return "Payment costs";
                case PaymentType.PaymentOther:
                    return "Other payment";
                case PaymentType.PaymentSalary:
                    return "Salary payment";
                case PaymentType.ReceiptDiscount:
                    return "Discount receipt";
                case PaymentType.ReceiptOther:
                    return "Other receipt";
                case PaymentType.ReceiptSell:
                    return "Sell receipt";
                case PaymentType.PaymentReturn:
                    return "Payment return";
                default:
                    return "";
            }
        }
    }
}
