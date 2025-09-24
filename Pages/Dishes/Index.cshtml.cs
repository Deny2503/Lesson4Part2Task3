using Lesson4Part2Task3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lesson4Part2Task3.Pages.Dishes
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public IList<Dish> Dishes { get; set; }
        public IList<Category> Categories { get; set; }

        [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            var query = _context.Dishes
                .Include(d => d.DishCategories)
                    .ThenInclude(dc => dc.Category)
                .Include(d => d.Restaurant)
                .AsQueryable();

            if (CategoryId.HasValue)
            {
                query = query.Where(d => d.DishCategories.Any(dc => dc.CategoryId == CategoryId.Value));
            }

            Dishes = await query.ToListAsync();
        }
    }
}
