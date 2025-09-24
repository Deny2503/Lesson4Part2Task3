using Lesson4Part2Task3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lesson4Part2Task3.Pages.Restaraunt
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public IList<Restaurant>

        Restaurants
        { get; set; }

        [BindProperty(SupportsGet = true)] public string SearchString { get; set; }
        [BindProperty(SupportsGet = true)] public string SortOrder { get; set; }
        [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
        private const int PageSize = 5;

        public async Task OnGetAsync()
        {
            var query = _context.Restaurants
            .Include(r => r.Dishes)
            .ThenInclude(d => d.DishCategories)
            .ThenInclude(dc => dc.Category)
            .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(r => r.Name.Contains(SearchString));
            }

            if (SortOrder == "price_desc")
            {
                foreach (var r in query)
                    r.Dishes = r.Dishes.OrderByDescending(d => d.Price).ToList();
            }
            else if (SortOrder == "price")
            {
                foreach (var r in query)
                    r.Dishes = r.Dishes.OrderBy(d => d.Price).ToList();
            }

            Restaurants = await query
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
        }
    }
}
