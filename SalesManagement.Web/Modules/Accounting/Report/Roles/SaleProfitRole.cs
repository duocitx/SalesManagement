using DSoft.Web.Security;

namespace Report.Roles
{
    public class SaleProfitRole : IRole
    {
        public string Value => "REPORT_SALE_PROFIT_ROLE";

        public string Text => "Sale profit report";

        public string[] SubRoles => new string[0];
    }
}
