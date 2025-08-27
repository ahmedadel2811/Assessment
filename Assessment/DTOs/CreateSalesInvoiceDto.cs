namespace Assessment.DTOs
{
    public class CreateSalesInvoiceDto
    {
        public int CustomerId { get; set; }
        public bool Paid { get; set; }
        public List<CreateSalesInvoiceDetailDto> Details { get; set; }
    }
}
