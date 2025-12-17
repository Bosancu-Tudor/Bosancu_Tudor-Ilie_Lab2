using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bosancu_Tudor_Ilie_Lab2.Data;
using Bosancu_Tudor_Ilie_Lab2.Models;
using Bosancu_Tudor_Ilie_Lab2.Models.ViewModels;

namespace Bosancu_Tudor_Ilie_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Bosancu_Tudor_Ilie_Lab2Context _context;

        public IndexModel(Bosancu_Tudor_Ilie_Lab2Context context)
        {
            _context = context;
        }

        public BookIndexData BookD { get; set; } = new BookIndexData();

        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
            // sort parameters
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "Author" ? "author_desc" : "Author";

            CurrentFilter = searchString;

            IQueryable<Book> booksIQ = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category);

            // SEARCH
            if (!String.IsNullOrEmpty(searchString))
            {
                booksIQ = booksIQ.Where(b =>
                    b.Name.Contains(searchString) ||
                    (b.Author != null &&
                     (b.Author.FirstName + " " + b.Author.LastName).Contains(searchString))
                );
            }

            // SORT
            booksIQ = sortOrder switch
            {
                "title_desc" => booksIQ.OrderByDescending(b => b.Name),
                "Author" => booksIQ.OrderBy(b => b.Author.LastName).ThenBy(b => b.Author.FirstName),
                "author_desc" => booksIQ.OrderByDescending(b => b.Author.LastName).ThenByDescending(b => b.Author.FirstName),
                _ => booksIQ.OrderBy(b => b.Name),
            };

            BookD.Books = await booksIQ.AsNoTracking().ToListAsync();
        }
    }
}
