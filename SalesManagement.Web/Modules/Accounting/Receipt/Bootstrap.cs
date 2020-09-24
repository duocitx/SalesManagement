using DSoft;
using DSoft.Dependency;
using Receipt.Services;

namespace Receipt
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<IReceiptService, ReceiptService>();
        }
    }
}
