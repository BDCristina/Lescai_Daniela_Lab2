using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lescai_Daniela_Lab2.Data;
using Lescai_Daniela_Lab2.Models;

namespace Lescai_Daniela_Lab2.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly Lescai_Daniela_Lab2.Data.BookContext _context;

        public DeleteModel(Lescai_Daniela_Lab2.Data.BookContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Lescai_Daniela_Lab2.Models.Authors Authors { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authors = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);

            if (authors is not null)
            {
                Authors = authors;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authors = await _context.Author.FindAsync(id);
            if (authors != null)
            {
                Authors = authors;
                _context.Author.Remove(Authors);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
