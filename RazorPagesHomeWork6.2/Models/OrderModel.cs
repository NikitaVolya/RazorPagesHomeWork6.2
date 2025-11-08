using System.ComponentModel.DataAnnotations;

namespace RazorPagesHomeWork6._2.Models
{
    public class OrderModel
    {
        public int Id { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required, MaxLength(100)]
        public string CustomerName { get; set; }

        public List<OrderProduct> OrderProducts { get; set; } = new();
    }
}
