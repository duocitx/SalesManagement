using DSoft.Data;
using System;

namespace People.Entities
{
    public class Person : BaseEntity, IAuditable
    {
        public PersonType Type { get; set; }

        public string Code { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Mobile { get; set; }

        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public int WardId { get; set; }
        public int VillageId { get; set; }
        public string Street { get; set; }

        public int ParentId { get; set; }

        public string PriceListsCode { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
