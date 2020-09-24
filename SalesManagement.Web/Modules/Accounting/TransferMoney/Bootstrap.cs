using DSoft;
using DSoft.Dependency;
using TransferMoney.Services;

namespace TransferMoney
{
    public class Bootstrap : IBootstrap
    {
        public void Initialize(IContainer container)
        {
            container.Register<ITransferMoneyService, TransferMoneyService>();
        }
    }
}
