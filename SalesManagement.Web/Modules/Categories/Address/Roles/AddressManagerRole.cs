using DSoft.Web.Security;

namespace Address.Roles
{
    public class AddressManagerRole : IRole
    {
        public string Value => "ADDRESS_MANAGER_ROLE";

        public string Text => "Address manager";

        public string[] SubRoles => new string[0];
    }
}
