using DSoft;
using DSoft.Data;
using SalesManagement.Web.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vouchers.Entities;

namespace Vouchers.Services
{
    public class VoucherService : BaseService<DataContext, Voucher, int>, IVoucherService
    {
        [Inject]
        protected IManagerRepository<VoucherItem> ItemRepository { get; set; }

        public VoucherService(IManagerRepository<Voucher, int> repository) : base(repository)
        {
        }

        public override Task Add(Voucher entity, CancellationToken cancellationToken = default)
        {
            entity.Approved = true;
            return base.Add(entity, cancellationToken);
        }

        public IList<VoucherItem> GetItems(string code)
        {
            var items = ItemRepository.Search(x => x.VoucherCode == code);
            return items.ToList();
        }

        public string GenerateCode(string prefix)
        {
            var lastIndex = Entities.Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .FirstOrDefault();
            if (lastIndex == default(Voucher))
            {
                return $"{prefix}00001";
            }
            int index = int.Parse(lastIndex.Code.Replace(prefix, string.Empty)) + 1;
            return $"{prefix}{index.ToString("D5")}";
        }
    }
}
