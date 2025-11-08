namespace RazorPagesHomeWork6._2.Models
{
    public class DishCategoryModel
    {
        public int DishId { get; set; }
        public DishModel Dish { get; set; }

        public int CategoryId { get; set; }
        public CategoryModel Category { get; set; }
    }
}
