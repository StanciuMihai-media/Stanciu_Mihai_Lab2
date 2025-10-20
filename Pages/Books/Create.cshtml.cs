using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stanciu_Mihai_Lab2.Data;
using Stanciu_Mihai_Lab2.Models;

namespace Stanciu_Mihai_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2Context _context;

        public CreateModel(Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = new Book();

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["PublisherID"] = new SelectList(await _context.Publisher.ToListAsync(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(await _context.Author
                                                    .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                                                    .ToListAsync(), "ID", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(await _context.Publisher.ToListAsync(), "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(await _context.Author
                                                        .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                                                        .ToListAsync(), "ID", "Name", Book.AuthorID);
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
