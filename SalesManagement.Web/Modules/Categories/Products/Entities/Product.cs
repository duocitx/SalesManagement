using DSoft.Data;
using System;

namespace Products.Entities
{
    public class Product : BaseEntity, IAuditable
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public long SaleOff { get; set; }
        public long Discount { get; set; }
        public int Weight { get; set; }
        public string Unit { get; set; }
        public long UnitPrice { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
