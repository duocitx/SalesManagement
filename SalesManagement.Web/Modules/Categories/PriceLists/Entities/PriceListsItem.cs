using DSoft.Data;

namespace PriceLists.Entities
{
    public class PriceListsItem : IEntity, IAuditable
    {
        public string PriceListsCode { get; set; }
        public string ProductCode { get; set; }
        public long SaleOff { get; set; }
        public long Discount { get; set; }
        public long UnitPrice { get; set; }
    }
}
