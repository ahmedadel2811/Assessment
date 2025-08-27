namespace Assessment.Models
{
    public class PurchaseInvoiceDetail
    {
        public int Id { get; set; }
        public int PurchaseInvoiceId { get; set; }
        public PurchaseInvoice PurchaseInvoice { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public int Amount { get; set; }
        public decimal Price { get; set; }
    }
}
