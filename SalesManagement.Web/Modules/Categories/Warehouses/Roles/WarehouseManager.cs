using DSoft.Web.Security;

namespace Warehouses.Roles
{
    public class WarehouseManager : IRole
    {
        public string Value => "CATEGORY_WAREHOUSE_MANAGER_ROLE";

        public string Text => "Warehouse catalog manager";

        public string[] SubRoles => new string[0];
    }
}
