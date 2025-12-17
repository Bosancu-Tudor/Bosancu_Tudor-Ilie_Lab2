using Bosancu_Tudor_Ilie_Lab2.Data;
using Bosancu_Tudor_Ilie_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bosancu_Tudor_Ilie_Lab2.Pages.Books
    
{

    [Authorize(Roles = "Admin")]
    public class EditModel :BookCategoriesPageModel
        
    {

        
        private readonly Bosancu_Tudor_Ilie_Lab2.Data.Bosancu_Tudor_Ilie_Lab2Context _context;

        public EditModel(Bosancu_Tudor_Ilie_Lab2.Data.Bosancu_Tudor_Ilie_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FullName");
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
                return NotFound();
            }

            // AICI ESTE CODUL NOU
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) // Păstrează asta ca să nu strici Lab 2!
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            // 1. Apelezi metoda pentru categoriile (checkbox-uri)
            PopulateAssignedCategoryData(_context, Book);

            // 2. Lista de Autori (Nume + Prenume concatenate)
            // Folosim Set<Author>() ca să fim siguri că merge
            var authorList = _context.Set<Author>().Select(x => new
            {
                x.ID,
                FullName = x.LastName + " " + x.FirstName
            });
            ViewData["AuthorID"] = new SelectList(authorList, "ID", "FullName");

            // 3. Lista de Edituri
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");

           
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int? id, string[]
selectedCategories)
        {
            if (id == null)
            {
                return NotFound();
            }
            //se va include Author conform cu sarcina de la lab 2
            var bookToUpdate = await _context.Book
            .Include(i => i.Publisher)
            .Include(i => i.BookCategories)
            .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(s => s.ID == id);
            if (bookToUpdate == null)
            {
                return NotFound();
            }
            //se va modifica AuthorID conform cu sarcina de la lab 2
            if (await TryUpdateModelAsync<Book>(
            bookToUpdate,
            "Book",
            i => i.Name, i => i.Author,
            i => i.Price, i => i.PublishingDate, i => i.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            //Apelam UpdateBookCategories pentru a aplica informatiile din checkboxuri la entitatea Books care
            //este editata
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);
            return Page();
        }
    }
}
