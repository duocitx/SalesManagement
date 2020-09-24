using DSoft.Data;
using System;

namespace Core.Entities
{
    public class Group : BaseEntity, IAuditable
    {
        public string Name { get; set; }
        public string Roles { get; set; }
        public bool IsSystem { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
