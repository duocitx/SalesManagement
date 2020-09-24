using System;

namespace Account.Models
{
    public class ProfileModel
    {
        public int Id { get; set; }
        public DateTime? Birthday { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string File { get; set; }
    }
}
