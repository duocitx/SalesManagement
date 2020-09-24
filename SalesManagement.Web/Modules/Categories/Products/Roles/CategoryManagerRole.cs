using DSoft.Web.Security;

namespace Products.Roles
{
    public class CategoryManagerRole : IRole
    {
        public string Value => "PRODUCT_CATEGORY_MANAGER_ROLE";

        public string Text => "Product category manager";

        public string[] SubRoles => new string[] { "PRODUCT_MANAGER_ROLE" };
    }
}
