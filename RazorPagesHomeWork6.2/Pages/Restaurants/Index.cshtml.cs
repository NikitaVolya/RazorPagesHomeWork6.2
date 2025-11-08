using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Data;
using RazorPagesHomeWork6._2.Models;

namespace RazorPagesHomeWork6._2.Pages.Restaurants
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<RestraurantModel> Restaurants { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Page { get; set; } = 1;

        private const int PageSize = 5;

        public async Task OnGetAsync()
        {
            var query = _context.Restaurants
                .Include(r => r.Dishes)
                    .ThenInclude(d => d.DishCategories)
                        .ThenInclude(dc => dc.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(Search))
                query = query.Where(r => r.Name.Contains(Search));

            if (SortOrder == "price")
                query = query.OrderBy(r => r.Dishes.Average(d => d.Price));

            Restaurants = await query
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
