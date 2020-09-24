using DSoft.Web.Security;

namespace Report.Roles
{
    public class AccountBalanceRole : IRole
    {
        public string Value => "REPORT_ACCOUNT_BALANCE_ROLE";

        public string Text => "Report of account balance";

        public string[] SubRoles => new string[0];
    }
}
