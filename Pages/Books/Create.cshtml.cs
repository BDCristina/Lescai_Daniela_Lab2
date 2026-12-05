using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lescai_Daniela_Lab2.Data;
using Lescai_Daniela_Lab2.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lescai_Daniela_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Lescai_Daniela_Lab2.Data.BookContext _context;

        public CreateModel(Lescai_Daniela_Lab2.Data.BookContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {   
            ViewData["PublisherID"] = new SelectList(
                _context.Set<Publisher>(),
                "ID",
                "PublisherName"
            );
            ViewData["AuthorsID"] = new SelectList(
                _context.Set<Lescai_Daniela_Lab2.Models.Authors>(),
                "ID",
                "FullName"
            );
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
