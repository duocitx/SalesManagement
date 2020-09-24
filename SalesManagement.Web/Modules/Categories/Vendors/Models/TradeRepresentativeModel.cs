using Address.Models;
using System.Linq;

namespace Vendors.Models
{
    public class TradeRepresentativeModel
    {
        public int Id { get; set; }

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
    }
}
