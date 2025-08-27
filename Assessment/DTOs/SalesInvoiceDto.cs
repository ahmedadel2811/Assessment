namespace Assessment.DTOs
{
    public class SalesInvoiceDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Paid { get; set; }
        public DateTime Date { get; set; }
        public List<SalesInvoiceDetailDto> Details { get; set; }
    }
}
