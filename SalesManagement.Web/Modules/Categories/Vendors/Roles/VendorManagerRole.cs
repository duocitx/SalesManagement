using DSoft.Web.Security;

namespace Vendors.Roles
{
    public class VendorManagerRole : IRole
    {
        public string Value => "VENDOR_MANAGER_ROLE";

        public string Text => "Vendor manager";

        public string[] SubRoles => new string[0];
    }
}
