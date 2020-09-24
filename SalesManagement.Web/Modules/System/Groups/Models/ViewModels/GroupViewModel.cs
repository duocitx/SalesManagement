using DSoft.Web.Security;
using System.Collections.Generic;

namespace Groups.Models.ViewModels
{
    public class GroupViewModel
    {
        public GroupModel Item { get; set; }
        public IReadOnlyDictionary<string, List<IRole>> Roles { get; set; }
    }
}
