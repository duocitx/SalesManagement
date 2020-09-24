using DSoft.Web.Security;

namespace Stock.Roles
{
    public class SaleReportRole : IRole
    {
        public string Value => "SALE_REPORT_ROLE";

        public string Text => "Report of sale role";

        public string[] SubRoles => new string[0];
    }
}
