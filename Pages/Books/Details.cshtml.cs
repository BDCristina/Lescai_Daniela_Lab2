using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lescai_Daniela_Lab2.Data;
using Lescai_Daniela_Lab2.Models;

namespace Lescai_Daniela_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Lescai_Daniela_Lab2.Data.BookContext _context;

        public DetailsModel(Lescai_Daniela_Lab2.Data.BookContext context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // var book = await _context.Book.FirstOrDefaultAsync(m => m.id == id); initial
            var book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .FirstOrDefaultAsync(m => m.id == id);

            if (book is not null)
            {
                Book = book;

                return Page();
            }

            return NotFound();
        }
    }
}
