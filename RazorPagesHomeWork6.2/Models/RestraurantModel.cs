namespace RazorPagesHomeWork6._2.Models
{
    public class RestraurantModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public List<DishModel> Dishes { get; set; } = new();
    }
}
