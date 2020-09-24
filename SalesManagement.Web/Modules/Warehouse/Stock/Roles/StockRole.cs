using DSoft.Web.Security;

namespace Users.Roles
{
    public class StockRole : IRole
    {
        public string Value => "STOCKKEEPER_ROLE";
        public string Text => "Stockkeeper";
        public string[] SubRoles => new string[0];
    }
}
