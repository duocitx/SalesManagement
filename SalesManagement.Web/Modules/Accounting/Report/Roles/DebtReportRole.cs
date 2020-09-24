using DSoft.Web.Security;

namespace Report.Roles
{
    public class DebtReportRole : IRole
    {
        public string Value => "REPORT_DEBT_ROLE";

        public string Text => "Debt report";

        public string[] SubRoles => new string[0];
    }
}
