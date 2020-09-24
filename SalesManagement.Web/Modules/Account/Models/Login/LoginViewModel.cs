using DSoft.Web.Mvc.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Account.Models
{
    public class LoginViewModel : BaseViewModel
    {
        [Required]
        public string Account { get; set; }
        [Required]
        public string Token { get; set; }
        public string R { get; set; }
    }
}