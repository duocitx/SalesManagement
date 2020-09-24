using DSoft.Web.Security;

namespace Groups.Roles
{
    public class GroupRole : IRole
    {
        public string Value => "GROUP_ROLE";
        public string Text => "View user groups";
        public string[] SubRoles => new string[0];
    }

    public class GroupManagerRole : IRole
    {
        public string Value => "GROUP_MANAGER_ROLE";
        public string Text => "Manager user groups";
        public string[] SubRoles => new string[] { "GROUP_ROLE" };
    }
}
