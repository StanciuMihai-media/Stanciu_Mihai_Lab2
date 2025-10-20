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
    public class EditModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2Context _context;

        public EditModel(Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = new Book();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Book
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (book == null) return NotFound();

            Book = book;

            ViewData["PublisherID"] = new SelectList(await _context.Publisher.ToListAsync(), "ID", "PublisherName", Book.PublisherID);
            ViewData["AuthorID"] = new SelectList(
                                        await _context.Author
                                            .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                                            .ToListAsync(),
                                        "ID", "Name", Book.AuthorID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(await _context.Publisher.ToListAsync(), "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(
                                            await _context.Author
                                                .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                                                .ToListAsync(),
                                            "ID", "Name", Book.AuthorID);
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Book.AnyAsync(e => e.ID == Book.ID);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
