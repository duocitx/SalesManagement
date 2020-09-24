using DSoft;
using DSoft.Web.Mvc;
using SalesManagement.Web.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Mvc;
using Vouchers;
using Vouchers.Entities;

namespace Stock.Controllers
{
    public class FixController : AdminController
    {
        [Inject]
        protected IManagerRepository<Voucher> voucherRepository;

        [Inject]
        protected IManagerRepository<VoucherItem> itemRepository;
        [Inject]
        protected IManagerRepository<Entities.Stock, int> stockRepository;

        public async Task<ActionResult> Index()
        {
            var vouchers = voucherRepository.Search(x =>
                x.Type == VoucherType.Export ||
                x.Type == VoucherType.Import ||
                x.Type == VoucherType.Return ||
                x.Type == VoucherType.Transfer,
                q => q.OrderBy(x => x.CreatedTime)).ToList();
            foreach (var voucher in vouchers)
            {
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var items = itemRepository.Search(x => x.VoucherCode == voucher.Code);
                    var stockItems = stockRepository.Search(x => x.VoucherCode == voucher.Code);
                    foreach (var i in stockItems)
                    {
                        stockRepository.Remove(i);
                    }
                    await stockRepository.Save();
                    foreach (var item in items)
                    {
                        switch (voucher.Type)
                        {
                            case VoucherType.Export:
                                stockRepository.Add(new Entities.Stock
                                {
                                    ProductCode = item.ProductCode,
                                    VoucherCode = voucher.Code,
                                    Type = -1,
                                    Quantity = item.Quantity,
                                    UnitPrice = item.Amount / item.Quantity,
                                    ImportUnitPrice = item.ImportUnitPrice,
                                    WarehouseCode = voucher.WarehouseCode,
                                    Amount = item.Amount,
                                    CreatedAt = voucher.CreatedTime
                                });
                                break;
                            case VoucherType.Import:
                            case VoucherType.Return:
                                stockRepository.Add(new Entities.Stock
                                {
                                    ProductCode = item.ProductCode,
                                    VoucherCode = voucher.Code,
                                    Type = 1,
                                    Quantity = item.Quantity,
                                    UnitPrice = item.ImportUnitPrice,
                                    ImportUnitPrice = item.ImportUnitPrice,
                                    WarehouseCode = voucher.WarehouseCode,
                                    Amount = item.Amount,
                                    CreatedAt = voucher.CreatedTime
                                });
                                break;
                            case VoucherType.Transfer:
                                stockRepository.Add(new Entities.Stock
                                {
                                    ProductCode = item.ProductCode,
                                    VoucherCode = voucher.Code,
                                    Type = -1,
                                    Quantity = item.Quantity,
                                    UnitPrice = item.Amount / item.Quantity,
                                    ImportUnitPrice = item.ImportUnitPrice,
                                    WarehouseCode = voucher.WarehouseCode,
                                    Amount = item.Amount,
                                    CreatedAt = voucher.CreatedTime
                                });
                                stockRepository.Add(new Entities.Stock
                                {
                                    ProductCode = item.ProductCode,
                                    VoucherCode = voucher.Code,
                                    Type = 1,
                                    Quantity = item.Quantity,
                                    UnitPrice = item.Amount / item.Quantity,
                                    ImportUnitPrice = item.Amount / item.Quantity,
                                    WarehouseCode = voucher.WarehouseCode2,
                                    Amount = item.Amount,
                                    CreatedAt = voucher.CreatedTime
                                });
                                break;
                            default:
                                break;
                        }
                    }
                    await stockRepository.Save();
                    transaction.Complete();
                }
            }
            return Json("OK");
        }
    }
}
