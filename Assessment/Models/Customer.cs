namespace Assessment.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<SalesInvoice> SalesInvoices { get; set; }
    }
}
