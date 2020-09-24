namespace Report.Models
{
    public class InventoryInfo
    {
        public double ImportQuantity { get; set; }
        public double ImportUnitPrice { get; set; }
        public double ImportAmount { get; set; }

        public double ExportQuantity { get; set; }
        public double ExportUnitPrice { get; set; }
        public double ExportAmount { get; set; }

        public double InventoryQuantity => ImportQuantity - ExportQuantity;
        public double InventoryUnitPrice => InventoryQuantity == 0 ? 0 : ImportUnitPrice;
        public double InventoryAmount => InventoryUnitPrice * InventoryQuantity;
    }

    public class InventorySummaryInfo
    {
        public double ImportQuantity { get; set; }
        public double ImportAmount { get; set; }

        public double ExportQuantity { get; set; }
        public double ExportAmount { get; set; }

        public double InventoryQuantity { get; set; }
        public double InventoryAmount { get; set; }
    }
}
