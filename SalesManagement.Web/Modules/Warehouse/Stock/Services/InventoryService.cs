using DSoft.Linq.Expressions;
using DSoft.Pagination;
using People;
using Stock.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Stock.Services
{
    public partial class StockService
    {
        protected bool IsNegativeInventory(string productCode, int importQuantity, int exportQuantity, long importUnitPrice, string warehouseCode, string voucherCode = null)
        {
            var inventory = stockRepository.Entities
              .Where(x => x.ProductCode == productCode && x.ImportUnitPrice == importUnitPrice && x.WarehouseCode == warehouseCode && x.VoucherCode != voucherCode)
              .Select(x => x.Type * x.Quantity).DefaultIfEmpty(0).Sum();

            var newInventory = inventory + importQuantity - exportQuantity;

            return newInventory < 0;
        }

        public PagedList<InventoryInStock> GetProductsInWarehouse(string customerCode, string warehouseCode, string voucherCode, DateTime toDate, string query, int pageIndex, int pageSize)
        {
            var customer = personRepository.Search(x => x.Code == customerCode && x.Type == PersonType.Customer).SingleOrDefault();
            if (customer == null)
            {
                return new PagedList<InventoryInStock>();
            }
            var priceLists = priceListsRepository.Search(x => x.PriceListsCode == customer.PriceListsCode && x.UnitPrice > 0).ToList();
            if (priceLists.Count == 0)
            {
                return new PagedList<InventoryInStock>();
            }

            var productCodes = priceLists.Select(x => x.ProductCode);
            var filter = FilterBuilder.New<Entities.Stock>(s => s.WarehouseCode == warehouseCode && productCodes.Contains(s.ProductCode));
            filter.And(s => s.CreatedAt <= toDate);
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                filter.And(s => s.VoucherCode != voucherCode);
            }
            var items = stockRepository
                .Search(filter)
                .GroupBy(s => new { s.ProductCode, s.ImportUnitPrice })
                .Select(g => new
                {
                    Code = g.Key.ProductCode,
                    g.Key.ImportUnitPrice,
                    Inventory = g.Select(x => x.Type * x.Quantity).DefaultIfEmpty(0).Sum()
                })
                .Where(s => s.Inventory > 0)
                .Join(productRepository.Entities, o => o.Code, i => i.Code, (s, i) => new InventoryInStock
                {
                    Code = s.Code,
                    Title = i.Title,
                    Unit = i.Unit,
                    ImportUnitPrice = s.ImportUnitPrice,
                    Weight = i.Weight,
                    Inventory = s.Inventory
                });

            var returnItems = items.Where(x => x.Code.Contains(query) || x.Title.Contains(query))
                .Pagination(pageIndex, pageSize);

            foreach (var item in returnItems)
            {
                var price = priceLists.SingleOrDefault(x => x.ProductCode == item.Code);
                item.UnitPrice = price.UnitPrice;
            }

            return returnItems;
        }

        public IList<InventoryInStock> GetProductsInWarehouse(string warehouseCode, string voucherCode, DateTime toDate)
        {
            var filter = FilterBuilder.New<Entities.Stock>(s => s.WarehouseCode == warehouseCode);
            filter.And(s => s.CreatedAt <= toDate);
            if (!string.IsNullOrWhiteSpace(voucherCode))
            {
                filter.And(s => s.VoucherCode != voucherCode);
            }
            var items = stockRepository
                .Search(filter)
                .GroupBy(s => new { s.ProductCode, s.ImportUnitPrice })
                .Select(g => new
                {
                    Code = g.Key.ProductCode,
                    g.Key.ImportUnitPrice,
                    Inventory = g.Select(x => x.Type * x.Quantity).DefaultIfEmpty(0).Sum()
                })
                .Where(s => s.Inventory > 0)
                .Join(productRepository.Entities, o => o.Code, i => i.Code, (s, i) => new InventoryInStock
                {
                    Code = s.Code,
                    Title = i.Title,
                    Unit = i.Unit,
                    UnitPrice = s.ImportUnitPrice,
                    Weight = i.Weight,
                    Inventory = s.Inventory
                });

            return items.ToList();
        }
    }
}
