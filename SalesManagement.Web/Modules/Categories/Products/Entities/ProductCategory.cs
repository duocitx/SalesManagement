using DSoft.Data;
using System;

namespace Products.Entities
{
    public class ProductCategory : BaseEntity, IAuditable
    {
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
