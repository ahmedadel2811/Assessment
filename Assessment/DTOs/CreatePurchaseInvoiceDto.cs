namespace Assessment.DTOs
{
    public class CreatePurchaseInvoiceDto
    {
        public int VendorId { get; set; }
        public bool Paid { get; set; }
        public List<CreatePurchaseInvoiceDetailDto> Details { get; set; }
    }
}
