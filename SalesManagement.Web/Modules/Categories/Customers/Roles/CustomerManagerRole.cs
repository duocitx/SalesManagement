using DSoft.Web.Security;

namespace Customers.Roles
{
    public class CustomerManagerRole : IRole
    {
        public string Value => "CUSTOMER_MANAGER_ROLE";

        public string Text => "Customer manager";

        public string[] SubRoles => new string[0];
    }
}
