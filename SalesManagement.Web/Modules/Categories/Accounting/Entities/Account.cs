using DSoft.Data;
using System;

namespace Accounting.Entities
{
    public class Account : BaseEntity, IAuditable
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string ParentCode { get; set; }
        public string WarehouseCode { get; set; }
        public bool IsSystem { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
