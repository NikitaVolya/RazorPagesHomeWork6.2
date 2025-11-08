using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Data;
using RazorPagesHomeWork6._2.Models;

namespace RazorPagesHomeWork6._2.Pages.Dishes
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<DishModel> Dishes { get; set; }
        public List<CategoryModel> Categories { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            var query = _context.Dishes
                .Include(d => d.Restaurant)
                .Include(d => d.DishCategories)
                    .ThenInclude(dc => dc.Category)
                .AsQueryable();

            if (CategoryId.HasValue)
                query = query.Where(d => d.DishCategories.Any(dc => dc.CategoryId == CategoryId));

            Dishes = await query.ToListAsync();
        }
    }
}
