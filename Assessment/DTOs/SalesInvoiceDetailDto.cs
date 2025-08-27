namespace Assessment.DTOs
{
    public class SalesInvoiceDetailDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Amount { get; set; }
        public decimal Price { get; set; }
        public decimal Profit { get; set; }
    }
}
