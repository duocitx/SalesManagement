using AutoMapper;
using System.Collections.Generic;

namespace Vouchers
{
    public enum PaymentType
    {
        None = 0,
        /// <summary>
        /// Thu chiết khấu
        /// </summary>
        ReceiptDiscount = 1,
        /// <summary>
        /// Thu bán hàng
        /// </summary>
        ReceiptSell,
        /// <summary>
        /// Thu khác
        /// </summary>
        ReceiptOther,
        /// <summary>
        /// Chi mua hàng
        /// </summary>
        PaymentBuy,
        /// <summary>
        /// Chi phí mua/bán hàng
        /// </summary>
        PaymentCost,
        /// <summary>
        /// Chi lương
        /// </summary>
        PaymentSalary,
        /// <summary>
        /// Chi khác
        /// </summary>
        PaymentOther,
        /// <summary>
        /// Trả lại tiền cho khách hàng
        /// </summary>
        PaymentReturn
    }

    public class PaymentTypeOption
    {
        public PaymentType Value { get; set; }
        public string Text { get; set; }
    }

    public class PaymentTypeOptions : List<PaymentTypeOption>
    {
        public string this[PaymentType key]
        {
            get
            {
                return Find(x => x.Value == key).Text;
            }
        }

        private static PaymentTypeOptions paymentOptions;
        private static PaymentTypeOptions receiptOptions;

        public static PaymentTypeOptions PaymentOptions => GetPaymentOptions();

        public static PaymentTypeOptions ReceiptOptions => GetReceiptOptions();

        private static PaymentTypeOptions GetPaymentOptions()
        {
            if (paymentOptions == null)
            {
                paymentOptions = new PaymentTypeOptions()
                {
                    new PaymentTypeOption
                    {
                        Value = PaymentType.PaymentBuy,
                        Text = Mapper.Map<string>(PaymentType.PaymentBuy)
                    },
                    new PaymentTypeOption
                    {
                        Value = PaymentType.PaymentCost,
                        Text = Mapper.Map<string>(PaymentType.PaymentCost)
                    },
                    new PaymentTypeOption
                    {
                        Value = PaymentType.PaymentSalary,
                        Text = Mapper.Map<string>(PaymentType.PaymentSalary)
                    },
                    new PaymentTypeOption
                    {
                        Value = PaymentType.PaymentReturn,
                        Text = Mapper.Map<string>(PaymentType.PaymentReturn)
                    },
                    new PaymentTypeOption
                    {
                        Value = PaymentType.PaymentOther,
                        Text = Mapper.Map<string>(PaymentType.PaymentOther)
                    }
                };
            }
            return paymentOptions;
        }

        private static PaymentTypeOptions GetReceiptOptions()
        {
            if (receiptOptions == null)
            {
                receiptOptions = new PaymentTypeOptions()
                {
                    new PaymentTypeOption
                    {
                        Value = PaymentType.ReceiptSell,
                        Text = Mapper.Map<string>(PaymentType.ReceiptSell)
                    },
                    /*
                    new PaymentTypeOption
                    {
                        Value = PaymentType.ReceiptDiscount,
                        Text = Mapper.Map<string>(PaymentType.ReceiptDiscount)
                    },
                    */
                    new PaymentTypeOption
                    {
                        Value = PaymentType.ReceiptOther,
                        Text = Mapper.Map<string>(PaymentType.ReceiptOther)
                    }
                };
            }
            return receiptOptions;
        }
    }
}
