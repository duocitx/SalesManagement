using System.Collections.Generic;

namespace Users.Models.ViewModels
{
    public class UserViewModel
    {
        public UserModel Item { get; set; }
        public IEnumerable<GroupModel> Groups { get; set; }
    }
}
