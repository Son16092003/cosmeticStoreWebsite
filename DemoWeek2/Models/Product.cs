namespace DemoWeek2.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public double? Price { get; set; }
        public double? Quantity { get; set; }

        public string? Image { get; set; }
        public string? Description { get; set; }
        
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public double? Discount { get; set; }
        public DateTime? Date { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; } = new List<OrderProduct>();
    }
}
