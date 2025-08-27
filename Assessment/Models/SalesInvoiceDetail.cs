namespace Assessment.Models
{
    public class SalesInvoiceDetail
    {
        public int Id { get; set; }

        public int SalesInvoiceId { get; set; }
        public SalesInvoice SalesInvoice { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public int Amount { get; set; }
        public decimal Price { get; set; }
        public decimal Profit { get; set; }
    }
}
