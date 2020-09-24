using DSoft.Web.Security;

namespace Stock.Roles
{
    public class ApproverRole : IRole
    {
        public string Value => "WAREHOUSE_MANAGER_ROLE";

        public string Text => "warehouse manager";

        public string[] SubRoles => new string[] { "STOCKKEEPER_ROLE", "INVENTORY_REPORT_ROLE" };
    }
}
