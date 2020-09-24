using Address.Models;
using System;
using System.Linq;

namespace Report.Models
{
    public class PersonModel
    {
        public int Id { get; set; }
        public string Type { get; set; }

        public string Code { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Mobile { get; set; }

        public LocationModel Province { get; set; }
        public LocationModel District { get; set; }
        public LocationModel Ward { get; set; }
        public LocationModel Village { get; set; }
        public string Street { get; set; }
        public string Address => string.Join(", ", new string[] { Street, Village?.Title, Ward?.Title, District?.Title, Province?.Title }.Where(s => string.IsNullOrWhiteSpace(s) == false));

        public int ParentId { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
