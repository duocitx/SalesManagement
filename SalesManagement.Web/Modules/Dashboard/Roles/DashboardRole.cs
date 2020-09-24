using DSoft.Web.Security;

namespace Dashboard.Roles
{
    public class DashboardRole : IRole
    {
        public string Value => "DASHBOARD_ROLE";

        public string Text => "View dashboard";

        public string[] SubRoles => new string[0];
    }
}
