using DSoft.Web.Security;

namespace Journal.Roles
{
    public class Role : IRole
    {
        public string Value => "ACCOUNTING_ROLE";

        public string Text => "Accounting";

        public string[] SubRoles => new string[0];
    }

    public class ManagerRole : IRole
    {
        public string Value => "ACCOUNTING_MANAGER_ROLE";

        public string Text => "Accounting manager";

        public string[] SubRoles => new string[] { "ACCOUNTING_ROLE" };
    }
}
