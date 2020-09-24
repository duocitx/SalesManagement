namespace Report.Models.Sale
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }

        public int Weight { get; set; }
        public long Amount { get; set; }
    }
}
