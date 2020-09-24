using DSoft.Web.Security;

namespace PriceLists.Roles
{
    public class PriceListsRole : IRole
    {
        public string Value => "PRICE_LISTS_MANAGER_ROLE";

        public string Text => "Price lists manager role";

        public string[] SubRoles => new string[0];
    }
}
