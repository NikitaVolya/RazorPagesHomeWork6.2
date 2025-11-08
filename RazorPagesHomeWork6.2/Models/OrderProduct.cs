using System.ComponentModel.DataAnnotations;

namespace RazorPagesHomeWork6._2.Models
{
    public class OrderProduct
    {
        public int OrderId { get; set; }
        public OrderModel Order { get; set; }

        public int ProductId { get; set; }
        public ProductModel Product { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
