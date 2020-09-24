using DSoft.Data;
using System;

namespace Core.Entities
{
    public class User : BaseEntity, IAuditable
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool Activated { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
