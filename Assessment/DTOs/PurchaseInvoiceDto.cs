namespace Assessment.DTOs
{
    public class PurchaseInvoiceDto
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Paid { get; set; }
        public DateTime Date { get; set; }
        public List<PurchaseInvoiceDetailDto> Details { get; set; }
    }
}
