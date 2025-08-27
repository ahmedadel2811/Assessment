namespace Assessment.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalesPrice { get; set; }
        public int Balance { get; set; } // Inventory quantity
    }
}
