namespace SalesManagement.Web.Models
{
    public class MenuViewModel
    {
        public int Id { get; set; }
        public int? LinkId { get; set; }
        public string Title { get; set; }
        public string Target { get; set; }
        public string Url { get; set; }
        public int ParentId { get; set; }
        public int Weight { get; set; }
        public bool Visible { get; set; }
        public string Photo { get; set; }
    }
}