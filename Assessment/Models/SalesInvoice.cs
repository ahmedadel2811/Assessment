namespace Assessment.Models
{
    public class SalesInvoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public decimal TotalPrice { get; set; }
        public bool Paid { get; set; }
        public DateTime Date { get; set; }

        public ICollection<SalesInvoiceDetail> Details { get; set; }
    }
}
