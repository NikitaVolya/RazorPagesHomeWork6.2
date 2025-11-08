using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Data;
using RazorPagesHomeWork6._2.Models;


namespace RazorPagesHomeWork6._2.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        public IList<OrderModel> Orders { get; set; } = new List<OrderModel>();

        [BindProperty(SupportsGet = true)]
        public string SearchName { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool SortDescending { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Page { get; set; } = 1;

        public int TotalPages { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Orders
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchName))
                query = query.Where(o => o.CustomerName.Contains(SearchName));

            query = SortDescending
                ? query.OrderByDescending(o => o.OrderDate)
                : query.OrderBy(o => o.OrderDate);

            int pageSize = 5;
            int totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            Orders = await query
                .Skip((Page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
