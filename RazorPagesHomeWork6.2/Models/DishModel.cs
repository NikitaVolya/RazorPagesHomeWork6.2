namespace RazorPagesHomeWork6._2.Models
{
    public class DishModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }

        public int RestaurantId { get; set; }
        public RestraurantModel Restaurant { get; set; }

        public List<DishCategoryModel> DishCategories { get; set; } = new();
    }
}
