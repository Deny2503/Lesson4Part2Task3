namespace Lesson4Part2Task3.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public ICollection<Dish> Dishes { get; set; }
    }
}
