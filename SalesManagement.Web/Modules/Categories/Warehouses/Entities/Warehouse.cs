using DSoft.Data;
using System;

namespace Warehouses.Entities
{
    public class Warehouse : BaseEntity, IAuditable
    {
        public string Code { get; set; }
        public string Title { get; set; }

        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public int WardId { get; set; }
        public int VillageId { get; set; }
        public string Street { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
