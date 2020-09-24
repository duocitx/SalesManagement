using DSoft.Web.Security;

namespace Stock.Roles
{
    public class InventoryRole : IRole
    {
        public string Value => "INVENTORY_REPORT_ROLE";

        public string Text => "Inventory report";

        public string[] SubRoles => new string[0];
    }
}
