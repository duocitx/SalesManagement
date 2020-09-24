using DSoft.Web.Security;

namespace Report.Roles
{
    public class CostRole : IRole
    {
        public string Value => "REPORT_COST_OF_ACTIVITY_ROLE";

        public string Text => "Cost of activity report";

        public string[] SubRoles => new string[0];
    }
}
