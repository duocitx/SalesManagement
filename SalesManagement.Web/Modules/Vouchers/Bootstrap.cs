using DSoft;
using DSoft.Dependency;
using Vouchers.Services;

namespace Vouchers
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IPaymentService, PaymentService>();
            container.Register<IVoucherService, VoucherService>();
        }
    }
}
