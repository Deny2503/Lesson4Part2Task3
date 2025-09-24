namespace Lesson4Part2Task3.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<DishCategory> DishCategories { get; set; }
    }
}
