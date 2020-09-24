using DSoft.Web.Mvc.ViewModels;
using System;

namespace Groups.Models
{
    public class GroupModel : BaseViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Roles { get; set; }
        public bool IsSystem { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
