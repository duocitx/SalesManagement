using DSoft.Web.Mvc.ViewModels;
using System;
using System.Collections.Generic;

namespace Users.Models
{
    public class UserModel : BaseViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool Activated { get; set; }
        // Profile
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }

        public IList<GroupModel> Groups { get; set; } = new List<GroupModel>();
    }
}
