using System.ComponentModel.DataAnnotations;

namespace RazorPagesHomeWork6._2.Models
{
    public class ProductModel
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public List<OrderProduct> OrderProducts { get; set; } = new();
    }
}
