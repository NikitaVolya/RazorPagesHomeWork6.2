namespace RazorPagesHomeWork6._2.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<DishCategoryModel> DishCategories { get; set; } = new();
    }
}
