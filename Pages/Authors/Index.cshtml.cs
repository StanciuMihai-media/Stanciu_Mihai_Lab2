using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stanciu_Mihai_Lab2.Data;
using Stanciu_Mihai_Lab2.Models;

namespace Stanciu_Mihai_Lab2.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly Stanciu_Mihai_Lab2Context _context;

        public IndexModel(Stanciu_Mihai_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Authors { get; set; } = new List<Author>();

        public async Task OnGetAsync()
        {
            Authors = await _context.Author.ToListAsync();
        }
    }
}
