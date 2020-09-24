using DSoft;
using DSoft.Dependency;
using Payment.Services;

namespace Payment
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IPaymentService, PaymentService>();
        }
    }
}
