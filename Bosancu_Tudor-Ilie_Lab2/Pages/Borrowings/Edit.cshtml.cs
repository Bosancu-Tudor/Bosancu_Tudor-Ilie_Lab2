using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Data;
using Bosancu_Tudor_Ilie_Lab2.Models;

namespace Bosancu_Tudor_Ilie_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Bosancu_Tudor_Ilie_Lab2Context _context;

        public EditModel(Bosancu_Tudor_Ilie_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);

            if (borrowing == null)
            {
                return NotFound();
            }

            Borrowing = borrowing;

            // Sarcina 1: în dropdown afișăm titlul cărții și email-ul membrului (nu ID-urile)
            ViewData["BookID"] = new SelectList(_context.Book, "ID", "Name", Borrowing.BookID);
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "Email", Borrowing.MemberID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // IMPORTANT: reîncărcăm listele ca să nu dispară dropdown-urile la erori
                ViewData["BookID"] = new SelectList(_context.Book, "ID", "Name", Borrowing.BookID);
                ViewData["MemberID"] = new SelectList(_context.Member, "ID", "Email", Borrowing.MemberID);

                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}
