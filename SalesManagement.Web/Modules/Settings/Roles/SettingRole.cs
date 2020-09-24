using DSoft.Web.Security;

namespace Settings.Roles
{
    public class SettingRole : IRole
    {
        public string Value => "SYSTEM_CONFIGURATION_MANAGER";

        public string Text => "System configuration manager";

        public string[] SubRoles => new string[0];
    }
}
