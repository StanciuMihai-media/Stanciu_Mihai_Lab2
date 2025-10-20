using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stanciu_Mihai_Lab2.Data;
using Stanciu_Mihai_Lab2.Models;

namespace Stanciu_Mihai_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2Context _context;

        public IndexModel(Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = new List<Book>();

        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public SelectList AuthorOptions { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var authorsQuery = await _context.Author
                .OrderBy(a => a.LastName)
                .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                .ToListAsync();

            AuthorOptions = new SelectList(authorsQuery, "ID", "Name", AuthorID);

            var query = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsQueryable();

            if (AuthorID.HasValue)
            {
                query = query.Where(b => b.AuthorID == AuthorID.Value);
            }

            Book = await query.ToListAsync();
        }
    }
}
