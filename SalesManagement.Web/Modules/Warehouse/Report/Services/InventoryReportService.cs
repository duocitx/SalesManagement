using DSoft;
using DSoft.Linq.Expressions;
using Report.Models;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using StockEntity = Stock.Entities.Stock;

namespace Report.Services
{
    public class InventoryReportService : IInventoryReportService
    {
        [Inject]
        protected IManagerRepository<StockEntity, int> stockRepository;

        public IList<Inventory> GetInventory(string warehouseCode, DateTime? fromDate, DateTime? toDate)
        {
            var filter = FilterBuilder.New<StockEntity>(s => s.WarehouseCode == warehouseCode);
            if (fromDate.HasValue)
            {
                filter.And(s => s.CreatedAt >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                filter.And(s => s.CreatedAt <= toDate.Value);
            }
            var inventories = stockRepository
                .Search(filter)
                .Select(s => s.ProductCode).Distinct().Select(x => new Inventory
                {
                    ProductCode = x
                }).ToList();
            foreach (var inventory in inventories)
            {
                var inventoryFilter = FilterBuilder.New<StockEntity>(s => s.WarehouseCode == warehouseCode);
                inventoryFilter.And(s => s.ProductCode == inventory.ProductCode);
                if (fromDate.HasValue)
                {
                    inventoryFilter.And(s => s.CreatedAt >= fromDate.Value);
                }
                if (toDate.HasValue)
                {
                    inventoryFilter.And(s => s.CreatedAt <= toDate.Value);
                }
                inventory.Items = stockRepository.Search(inventoryFilter).GroupBy(g => g.ImportUnitPrice)
                    .Select(g => new InventoryInfo
                    {
                        ImportUnitPrice = g.Key,
                        ImportAmount = g.Where(x => x.Type == 1).Select(x => x.Amount).DefaultIfEmpty(0).Sum(),
                        ImportQuantity = g.Where(x => x.Type == 1).Select(x => x.Quantity).DefaultIfEmpty(0).Sum(),
                        ExportUnitPrice = g.Where(x => x.Type == -1).Select(x => x.UnitPrice).DefaultIfEmpty(0).Average(),
                        ExportAmount = g.Where(x => x.Type == -1).Select(x => x.Amount).DefaultIfEmpty(0).Sum(),
                        ExportQuantity = g.Where(x => x.Type == -1).Select(x => x.Quantity).DefaultIfEmpty(0).Sum()
                    }).ToList();

                inventory.TotalImportQuantity = inventory.Items.Select(x => x.ImportQuantity).DefaultIfEmpty(0).Sum();
                inventory.TotalImportAmount = inventory.Items.Select(x => x.ImportAmount).DefaultIfEmpty(0).Sum();
                inventory.TotalExportQuantity = inventory.Items.Select(x => x.ExportQuantity).DefaultIfEmpty(0).Sum();
                inventory.TotalExportAmount = inventory.Items.Select(x => x.ExportAmount).DefaultIfEmpty(0).Sum();
                inventory.TotalInventoryQuantity = inventory.Items.Select(x => x.InventoryQuantity).DefaultIfEmpty(0).Sum();
                inventory.TotalInventoryAmount = inventory.Items.Select(x => x.InventoryAmount).DefaultIfEmpty(0).Sum();
            }
            return inventories;
        }
    }
}
