using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stanciu_Mihai_Lab2.Data;
using Stanciu_Mihai_Lab2.Models;

namespace Stanciu_Mihai_Lab2.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2Context _context;

        public CreateModel(Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = new Author();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Author.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
