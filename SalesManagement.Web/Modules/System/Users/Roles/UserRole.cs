using DSoft.Web.Security;

namespace Users.Roles
{
    public class UserRole : IRole
    {
        public string Value => "USER_ROLE";
        public string Text => "View users";
        public string[] SubRoles => new string[0];
    }

    public class UserChangePasswordRole : IRole
    {
        public string Value => "USER_CHANGE_PASSWORD_ROLE";
        public string Text => "Change user's password";
        public string[] SubRoles => new string[] { "USER_ROLE" };
    }

    public class UserManagerRole : IRole
    {
        public string Value => "USER_MANAGER_ROLE";
        public string Text => "Manager users";
        public string[] SubRoles => new string[] { "USER_ROLE", "USER_CHANGE_PASSWORD_ROLE" };
    }
}
