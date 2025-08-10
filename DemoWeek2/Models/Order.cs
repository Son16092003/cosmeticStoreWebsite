using System.ComponentModel.DataAnnotations;

namespace DemoWeek2.Models
{
    public class Order
    {
        public int? Id { get; set; }
        [StringLength(450)]// chiều dài bằng userid trong bảng user dùng cho identity
        public double Total { get; set; }
        public double CusID { get; set; }
        public string UserId { get; set; } = null!;
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        public double Address { get; set; }

        public ICollection<OrderProduct>? OrderProducts { get; set; } = new List<OrderProduct>(); 
    }
}
