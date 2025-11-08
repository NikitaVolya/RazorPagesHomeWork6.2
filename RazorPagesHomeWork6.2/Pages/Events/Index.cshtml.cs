using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Data;
using RazorPagesHomeWork6._2.Models;

namespace RazorPagesHomeWork6._2.Pages.Events
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public List<EventModel> Events { get; set; } = new();
        public string CurrentFilter { get; set; }
        public string SortOrder { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public async Task OnGetAsync(string search, string sortOrder, int page = 1)
        {
            var query = _context.Events
                .Include(e => e.Participants)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Title.Contains(search) || e.Location.Contains(search));
            }

            if (sortOrder == "count")
                query = query.OrderByDescending(e => e.Participants.Count);
            else
                query = query.OrderBy(e => e.Date);

            const int pageSize = 10;
            int totalItems = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            CurrentPage = page;

            Events = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            CurrentFilter = search;
            SortOrder = sortOrder;
        }
    }
}
