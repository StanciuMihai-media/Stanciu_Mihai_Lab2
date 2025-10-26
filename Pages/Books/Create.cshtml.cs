using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stanciu_Mihai_Lab2.Data;
using Stanciu_Mihai_Lab2.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Stanciu_Mihai_Lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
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
            ViewData["PublisherID"] = new SelectList(
                await _context.Publisher.ToListAsync(), "ID", "PublisherName");

            ViewData["AuthorID"] = new SelectList(
                await _context.Author
                    .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName })
                    .ToListAsync(),
                "ID", "Name");

            PopulateAssignedCategoryData(_context, Book);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            // Eliminăm validarea pentru colecția BookCategories (care nu se leagă automat)
            ModelState.Remove("Book.Publisher");
            ModelState.Remove("Book.Author");
            ModelState.Remove("Book.BookCategories");

            if (!ModelState.IsValid)
            {
                // Repopulăm dropdown-urile dacă apare o eroare
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(_context.Author
                    .Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName }),
                    "ID", "Name", Book.AuthorID);

                PopulateAssignedCategoryData(_context, Book);
                return Page();
            }

            // Adăugăm cartea și categoriile selectate
            _context.Book.Add(Book);
            UpdateBookCategories(_context, selectedCategories, Book);

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
