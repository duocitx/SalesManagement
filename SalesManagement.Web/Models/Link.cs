using DSoft.Data;

namespace SalesManagement.Web.Models
{
    public class Link : BaseEntity
    {
        public string Language { get; set; }
        public string Url { get; set; }
        public int? PostId { get; set; }
        public int? CategoryId { get; set; }
    }
}
