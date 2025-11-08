using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Data;
using RazorPagesHomeWork6._2.Models;

namespace RazorPagesHomeWork6._2.Pages.Participants
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;
        public DetailsModel(AppDbContext context) => _context = context;

        public ParticipantModel? Participant { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Participant = await _context.Participants
                .Include(p => p.Events)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Participant == null)
                return NotFound();

            return Page();
        }
    }
}
