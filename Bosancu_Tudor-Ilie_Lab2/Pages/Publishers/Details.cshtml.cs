using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Data;
using Bosancu_Tudor_Ilie_Lab2.Models;

namespace Bosancu_Tudor_Ilie_Lab2.Pages.Publishers
{
    public class DetailsModel : PageModel
    {
        private readonly Bosancu_Tudor_Ilie_Lab2.Data.Bosancu_Tudor_Ilie_Lab2Context _context;

        public DetailsModel(Bosancu_Tudor_Ilie_Lab2.Data.Bosancu_Tudor_Ilie_Lab2Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            else
            {
                Publisher = publisher;
            }
            return Page();
        }
    }
}
