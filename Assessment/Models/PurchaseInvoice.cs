namespace Assessment.Models
{
    public class PurchaseInvoice
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }
        public decimal TotalPrice { get; set; }
        public bool Paid { get; set; }
        public DateTime Date { get; set; }

        public ICollection<PurchaseInvoiceDetail> Details { get; set; }
    }
}
