using DSoft.Web.Security;

namespace Products.Roles
{
    public class ProductManagerRole : IRole
    {
        public string Value => "PRODUCT_MANAGER_ROLE";

        public string Text => "Product manager";

        public string[] SubRoles => new string[0];
    }
}
