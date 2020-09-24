using Accounting.Entities;
using Dashboard.Models;
using DSoft;
using SalesManagement.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Vouchers;
using Vouchers.Entities;
using Warehouses.Entities;
using StockEntity = Stock.Entities.Stock;

namespace Dashboard.Services
{
    public class ChartService : IChartService
    {
        [Inject]
        protected IManagerRepository<Voucher> repository;
        [Inject]
        protected IManagerRepository<VoucherItem> voucherItemRepository;
        [Inject]
        protected IManagerRepository<Warehouse> warehouseRepository;
        [Inject]
        protected IManagerRepository<StockEntity> stockRepository;
        [Inject]
        protected IManagerRepository<Account> accountRepository;

        public SalesByMonthDataViewModel GetSalesByYear(int year, int month)
        {
            SalesByMonthDataViewModel model = new SalesByMonthDataViewModel
            {
                Year = year,
                Month = month
            };

            // Mua vào
            var imports = repository.Search(x => x.Type == VoucherType.Import && x.CreatedTime.Year == year && x.CreatedTime.Month == month)
                .GroupBy(x => new { x.CreatedTime.Month, x.CreatedTime.Day })
                .Select(g => new
                {
                    Day = g.Key,
                    Amount = g.Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum(),
                    Weight = g.Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum()
                }).ToList();

            model.Buy = new ChartDataViewModel
            {
                Labels = imports.Select(x => $"{x.Day.Day.ToString("00")}/{x.Day.Month.ToString("00")}")
            };

            model.BuyWeight = new ChartDataViewModel
            {
                Labels = imports.Select(x => $"{x.Day.Day.ToString("00")}/{x.Day.Month.ToString("00")}")
            };

            var buyAmount = new ChartDatasetViewModel
            {
                Label = "Buy Amount",
                BorderColor = "#63c2de",
                Data = imports.Select(x => x.Amount).DefaultIfEmpty(0).ToList()
            };
            model.Buy.Datasets.Add(buyAmount);
            model.TotalBuyAmount = buyAmount.Data.Sum();

            var buyWeight = new ChartDatasetViewModel
            {
                Label = "Buy Weight",
                BorderColor = "#f86c6b",
                Data = imports.Select(x => (long)x.Weight).DefaultIfEmpty(0).ToList()
            };
            model.BuyWeight.Datasets.Add(buyWeight);
            model.TotalBuyWeight = buyWeight.Data.Sum();

            // Bán ra
            var exports = repository.Search(x => x.Type == VoucherType.Export && x.CreatedTime.Year == year && x.CreatedTime.Month == month)
                .GroupBy(x => new { x.CreatedTime.Month, x.CreatedTime.Day })
                .Select(g => new
                {
                    Day = g.Key,
                    Amount = g.Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum(),
                    Weight = g.Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum()
                }).ToList();

            model.Sell = new ChartDataViewModel
            {
                Labels = exports.Select(x => $"{x.Day.Day.ToString("00")}/{x.Day.Month.ToString("00")}")
            };

            model.SellWeight = new ChartDataViewModel
            {
                Labels = exports.Select(x => $"{x.Day.Day.ToString("00")}/{x.Day.Month.ToString("00")}")
            };

            var sellAmount = new ChartDatasetViewModel
            {
                Label = "Sell Amount",
                BorderColor = "#4dbd74",
                Data = exports.Select(x => x.Amount).DefaultIfEmpty(0).ToList()
            };
            model.Sell.Datasets.Add(sellAmount);
            model.TotalSellAmount = sellAmount.Data.Sum();

            var sellWeight = new ChartDatasetViewModel
            {
                Label = "Sell Weight",
                BorderColor = "#ffc107",
                Data = exports.Select(x => (long)x.Weight).DefaultIfEmpty(0).ToList()
            };
            model.SellWeight.Datasets.Add(sellWeight);
            model.TotalSellWeight = sellWeight.Data.Sum();

            return model;
        }

        public IList<WarehouseSummaryViewModel> GetWarehouseSummaries()
        {
            var warehouses = warehouseRepository.Search().Select(x => new WarehouseSummaryViewModel
            {
                Code = x.Code,
                Title = x.Title
            }).ToList();

            foreach (var warehouse in warehouses)
            {
                // Phiếu nhập kho
                var imports = repository.Search(x => x.Type == VoucherType.Import && x.WarehouseCode == warehouse.Code);

                // Chi
                var payments = from i in voucherItemRepository.Entities
                               join v in repository.Entities on i.VoucherCode equals v.Code
                               where
                                   (v.Type == VoucherType.BankPayment || v.Type == VoucherType.CashPayment)
                               select new
                               {
                                   i,
                                   v.Type,
                                   v.PaymentType,
                                   v.CreditAccountCode
                               };

                // Phiếu xuất kho
                var exports = repository.Search(x => x.Type == VoucherType.Export && x.WarehouseCode == warehouse.Code);

                // Thu
                var receivements = from i in voucherItemRepository.Entities
                                   join v in repository.Entities on i.VoucherCode equals v.Code
                                   where
                                       (v.Type == VoucherType.BankReceipt || v.Type == VoucherType.CashReceipt)
                                   select new
                                   {
                                       i,
                                       v.Type,
                                       v.PaymentType,
                                       v.DebtAccountCode
                                   };

                #region Công nợ công ty
                // Tiền phải trả cho công ty
                warehouse.CompanyDebt = imports.Select(x => x.TotalPrice - x.TotalSaleOff - x.TotalDiscount).DefaultIfEmpty(0).Sum();

                var voucherCodes = imports.Select(x => x.Code);
                var payed = payments.Where(x => x.PaymentType == PaymentType.PaymentBuy && voucherCodes.Contains(x.i.ProductCode)).Select(x => x.i.Amount).DefaultIfEmpty(0).Sum();
                // Trừ số tiền đã trả
                warehouse.CompanyDebt -= payed;
                #endregion

                // Chi phí
                warehouse.Cost = imports.Select(x => x.TotalCost).DefaultIfEmpty(0).Sum();

                #region Công nợ khách hàng
                // Số tiền phải thu của khách hàng
                warehouse.CustomerCredit = exports.Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum();

                voucherCodes = exports.Select(x => x.Code);
                var received = receivements.Where(x => x.PaymentType == PaymentType.ReceiptSell && voucherCodes.Contains(x.i.ProductCode)).Select(x => x.i.Amount).DefaultIfEmpty(0).Sum();
                // Trừ số tiền đã thu
                warehouse.CustomerCredit -= received;
                #endregion

                // Số tiền bán ra
                warehouse.TotalSell = exports.Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum();

                var accounts = from a in accountRepository.Entities where a.WarehouseCode == warehouse.Code select a.Code;
                // Số tiền thu qua tk ngân hàng
                warehouse.TotalBank = receivements.Where(x => x.Type == VoucherType.BankReceipt && accounts.Contains(x.DebtAccountCode)).Select(x => x.i.Amount).DefaultIfEmpty(0).Sum();
                // Số tiền thu tiền mặt
                warehouse.TotalCrash = receivements.Where(x => x.Type == VoucherType.CashReceipt && accounts.Contains(x.DebtAccountCode)).Select(x => x.i.Amount).DefaultIfEmpty(0).Sum();
                // Số tiền chuyển khoản trong ngày
                warehouse.TotalTransfer = (from v in repository.Entities
                                           where
                                               (v.Type == VoucherType.TransferMoney)
                                               && accounts.Contains(v.CreditAccountCode)
                                           select v.TotalAmount).DefaultIfEmpty(0).Sum();

                // Tồn kho
                warehouse.Inventory = stockRepository
                    .Search(x => x.WarehouseCode == warehouse.Code)
                    .GroupBy(s => new { s.ProductCode, s.ImportUnitPrice })
                    .Select(g => new
                    {
                        Code = g.Key.ProductCode,
                        g.Key.ImportUnitPrice,
                        Inventory = g.Select(x => x.Type * x.Quantity).DefaultIfEmpty(0).Sum()
                    })
                    .Where(s => s.Inventory > 0)
                    .Select(x => x.Inventory * x.ImportUnitPrice).DefaultIfEmpty(0).Sum();

                // Số tiền chi
                var totalPayment = repository.Entities.Where(x => x.Type == VoucherType.CashPayment && accounts.Contains(x.CreditAccountCode)).Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum();
                warehouse.TotalRemain = warehouse.TotalCrash - totalPayment - warehouse.TotalTransfer;

                // Doanh thu bán hàng
                var totalBuy = imports.Select(x => x.TotalAmount).DefaultIfEmpty(0).Sum();
                warehouse.Total = warehouse.TotalSell + warehouse.Inventory - totalBuy;
            }

            return warehouses;
        }

        public ChartDataViewModel GetWeightByDay(int year, int month, int warning)
        {
            var items = repository.Search(x => (x.Type == VoucherType.Export || x.Type == VoucherType.Import)
                                            && x.CreatedTime.Year == year && x.CreatedTime.Month == month)
                .Select(x => new
                {
                    x.Type,
                    x.CreatedTime,
                    x.TotalWeight
                }).ToList();

            ChartDatasetViewModel exportData = new ChartDatasetViewModel
            {
                Label = "Xuất kho",
                BackgroundColor = "rgba(32, 168, 216, 0.1)",
                BorderColor = "#20a8d8"
            };
            ChartDatasetViewModel importData = new ChartDatasetViewModel
            {
                Label = "Nhập kho",
                BackgroundColor = "rgba(200, 206, 211, 0.1)",
                BorderColor = "#c8ced3"
            };
            ChartDatasetViewModel warningData = new ChartDatasetViewModel
            {
                Label = "Sản lượng định mức",
                BorderColor = "#f86c6b",
                Type = "line"
            };

            var dates = GetDates(year, month);

            foreach (var date in dates)
            {
                var importByDay = items.Where(x => x.CreatedTime.Day == date.Day && x.Type == VoucherType.Import)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();
                var exportByDay = items.Where(x => x.CreatedTime.Day == date.Day && x.Type == VoucherType.Export)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();

                importData.Data.Add(importByDay);
                exportData.Data.Add(exportByDay);
                warningData.Data.Add(warning);
            }

            ChartDataViewModel chart = new ChartDataViewModel
            {
                Labels = dates.Select(d => d.ToString("dd"))
            };

            chart.Datasets.Add(importData);
            chart.Datasets.Add(exportData);
            chart.Datasets.Add(warningData);

            return chart;
        }

        public ChartDataViewModel GetWeightByMonth(int year, int warning)
        {
            var items = repository.Search(x => (x.Type == VoucherType.Export || x.Type == VoucherType.Import)
                                            && x.CreatedTime.Year == year)
                .Select(x => new
                {
                    x.Type,
                    x.CreatedTime,
                    x.TotalWeight
                }).ToList();

            ChartDatasetViewModel exportData = new ChartDatasetViewModel
            {
                Label = "Xuất kho",
                BackgroundColor = "rgba(32, 168, 216, 0.1)",
                BorderColor = "#20a8d8"
            };
            ChartDatasetViewModel importData = new ChartDatasetViewModel
            {
                Label = "Nhập kho",
                BackgroundColor = "rgba(200, 206, 211, 0.1)",
                BorderColor = "#c8ced3"
            };
            ChartDatasetViewModel warningData = new ChartDatasetViewModel
            {
                Label = "Sản lượng định mức",
                BorderColor = "#f86c6b",
                Type = "line"
            };

            var months = new List<string>();

            for (var month = 1; month < 13; month++)
            {
                var importByMonth = items.Where(x => x.CreatedTime.Month == month && x.Type == VoucherType.Import)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();
                var exportByMonth = items.Where(x => x.CreatedTime.Month == month && x.Type == VoucherType.Export)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();

                importData.Data.Add(importByMonth);
                exportData.Data.Add(exportByMonth);
                warningData.Data.Add(warning);

                months.Add(month.ToString("00"));
            }

            ChartDataViewModel chart = new ChartDataViewModel
            {
                Labels = months
            };

            chart.Datasets.Add(importData);
            chart.Datasets.Add(exportData);
            chart.Datasets.Add(warningData);

            return chart;
        }

        public ChartDataViewModel GetWeightByYear(int warning)
        {
            var items = repository.Search(x => (x.Type == VoucherType.Export || x.Type == VoucherType.Import))
                .Select(x => new
                {
                    x.Type,
                    x.CreatedTime,
                    x.TotalWeight
                }).OrderBy(x => x.CreatedTime.Year).ToList();

            ChartDatasetViewModel exportData = new ChartDatasetViewModel
            {
                Label = "Xuất kho",
                BackgroundColor = "rgba(32, 168, 216, 0.1)",
                BorderColor = "#20a8d8"
            };
            ChartDatasetViewModel importData = new ChartDatasetViewModel
            {
                Label = "Nhập kho",
                BackgroundColor = "rgba(200, 206, 211, 0.1)",
                BorderColor = "#c8ced3"
            };
            ChartDatasetViewModel warningData = new ChartDatasetViewModel
            {
                Label = "Sản lượng định mức",
                BorderColor = "#f86c6b",
                Type = "line"
            };

            int minYear = items.First().CreatedTime.Year - 1;
            int maxYear = items.Last().CreatedTime.Year + 1;

            List<string> years = new List<string>();

            for (var year = minYear; year <= maxYear; year++)
            {
                var importByYear = items.Where(x => x.CreatedTime.Year == year && x.Type == VoucherType.Import)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();
                var exportByYear = items.Where(x => x.CreatedTime.Year == year && x.Type == VoucherType.Export)
                    .Select(x => x.TotalWeight).DefaultIfEmpty(0).Sum();

                importData.Data.Add(importByYear);
                exportData.Data.Add(exportByYear);
                warningData.Data.Add(warning);

                years.Add(year.ToString());
            }

            ChartDataViewModel chart = new ChartDataViewModel
            {
                Labels = years
            };

            chart.Datasets.Add(importData);
            chart.Datasets.Add(exportData);
            chart.Datasets.Add(warningData);

            return chart;
        }

        private List<DateTime> GetDates(int year, int month)
        {
            return Enumerable.Range(1, DateTime.DaysInMonth(year, month))
                             .Select(day => new DateTime(year, month, day))
                             .ToList();
        }
    }
}
