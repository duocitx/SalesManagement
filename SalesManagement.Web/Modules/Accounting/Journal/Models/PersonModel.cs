namespace Journal.Models
{
    public class PersonModel
    {
        public int Id { get; set; }

        public string Code { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }

        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public int WardId { get; set; }
        public int VillageId { get; set; }
        public string Street { get; set; }
    }
}
