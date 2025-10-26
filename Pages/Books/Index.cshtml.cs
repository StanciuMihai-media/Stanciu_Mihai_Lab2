using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stanciu_Mihai_Lab2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stanciu_Mihai_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2.Data.Stanciu_Mihai_Lab2Context _context;

        public IndexModel(Stanciu_Mihai_Lab2.Data.Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

       
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            BookD.Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                var book = BookD.Book
                    .Where(i => i.ID == id.Value)
                    .Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }

    public class BookData
    {
        public IEnumerable<Book> Book { get; set; }
        public IEnumerable<Category> Categories { get; set; }
    }
}
