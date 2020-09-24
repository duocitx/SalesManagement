using DSoft.Data;
using System;

namespace Address.Entities
{
    public class Location : BaseEntity, IAuditable
    {
        public string Title { get; set; }
        public LocationType Type { get; set; }
        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public int WardId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
