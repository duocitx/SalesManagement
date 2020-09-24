using System;
using Warehouses.Models;

namespace Accounting.Models
{
    public class AccountModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string ParentCode { get; set; }
        public bool IsSystem { get; set; }

        public WarehouseModel Warehouse { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
