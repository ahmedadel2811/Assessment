namespace Assessment.DTOs
{
    public class CreatePurchaseInvoiceDetailDto
    {
        public int ItemId { get; set; }
        public int Amount { get; set; }
        public decimal Price { get; set; }
    }
}
