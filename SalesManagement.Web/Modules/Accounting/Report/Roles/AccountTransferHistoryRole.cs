using DSoft.Web.Security;

namespace Report.Roles
{
    public class AccountTransferHistoryRole : IRole
    {
        public string Value => "REPORT_ACCOUNT_TRANSFER_HISTORY_ROLE";

        public string Text => "History of account transfer";

        public string[] SubRoles => new string[0];
    }
}
