using DSoft.Web.Security;

namespace Accounting.Roles
{
    public class AccountManagerRole : IRole
    {
        public string Value => "CATEGORY_ACCOUNT_MANAGER_ROLE";
        public string Text => "Accounting's account manager";
        public string[] SubRoles => new string[0];
    }
}
