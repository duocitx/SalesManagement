using Address.Models;
using System;
using System.Linq;

namespace Warehouses.Models
{
    public class WarehouseModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }

        public LocationModel Province { get; set; }
        public LocationModel District { get; set; }
        public LocationModel Ward { get; set; }
        public LocationModel Village { get; set; }
        public string Street { get; set; }
        public string Address => string.Join(", ", new string[] { Street, Village?.Title, Ward?.Title, District?.Title, Province?.Title }.Where(s => string.IsNullOrWhiteSpace(s) == false));

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
