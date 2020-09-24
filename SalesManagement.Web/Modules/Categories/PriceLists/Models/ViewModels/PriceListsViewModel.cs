using System.Collections.Generic;

namespace PriceLists.Models.ViewModels
{
    public class PriceListsViewModel : PriceListsModel
    {
        public IList<CustomerModel> Customers { get; set; }
        public IList<PriceListsItemModel> Products { get; set; }
    }
}
