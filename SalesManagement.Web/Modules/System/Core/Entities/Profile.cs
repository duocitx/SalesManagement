using DSoft.Data;
using System;

namespace Core.Entities
{
    public class Profile : BaseEntity, IAuditable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}
