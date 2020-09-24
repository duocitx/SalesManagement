using System;

namespace Products.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public long SaleOff { get; set; }
        public long Discount { get; set; }
        public int Weight { get; set; }
        public long UnitPrice { get; set; }
        public string Unit { get; set; }
        public ProductCategoryModel Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
