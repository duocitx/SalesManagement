using DSoft.Web.Security;

namespace Employees.Roles
{
    public class EmployeeManagerRole : IRole
    {
        public string Value => "EMPLOYEE_MANAGER_ROLE";

        public string Text => "Employee manager";

        public string[] SubRoles => new string[0];
    }
}
