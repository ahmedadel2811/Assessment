namespace Assessment.Models
{
    public class Vendor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; }
    }
}
