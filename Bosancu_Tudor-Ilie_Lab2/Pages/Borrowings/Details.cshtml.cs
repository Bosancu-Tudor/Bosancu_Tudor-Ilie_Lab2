using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Data;
using Bosancu_Tudor_Ilie_Lab2.Models;

namespace Bosancu_Tudor_Ilie_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Bosancu_Tudor_Ilie_Lab2Context _context;

        public DetailsModel(Bosancu_Tudor_Ilie_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book)
                    .ThenInclude(bk => bk.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (borrowing == null) return NotFound();

            Borrowing = borrowing;
            return Page();
        }
    }
}
