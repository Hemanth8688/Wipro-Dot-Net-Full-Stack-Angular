namespace ShopForHome.Api.DTOs
{
    public class ReportResponseDtos
    {
        public decimal Total { get; set; }
        public int Orders { get; set; }
        public int Items { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
    }
}
