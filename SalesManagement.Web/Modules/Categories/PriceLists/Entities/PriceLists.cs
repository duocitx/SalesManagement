using DSoft.Data;
using System;

namespace PriceLists.Entities
{
    public class PriceLists : BaseEntity, IAuditable
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool Activated { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
