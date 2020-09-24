using System.Collections.Generic;

namespace Modules.Models
{
    public class GroupModel
    {
        public string Title { get; set; }
        public IList<ModuleModel> Modules { get; set; }
    }
}
