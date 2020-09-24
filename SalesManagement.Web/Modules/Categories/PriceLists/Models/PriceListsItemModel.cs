using Products.Models;

namespace PriceLists.Models
{
    public class PriceListsItemModel
    {
        public ProductModel Product { get; set; }
        public long SaleOff { get; set; }
        public long Discount { get; set; }
        public long UnitPrice { get; set; }
    }
}
