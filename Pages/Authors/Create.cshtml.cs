using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lescai_Daniela_Lab2.Data;
using Lescai_Daniela_Lab2.Models;

namespace Lescai_Daniela_Lab2.Pages.Authors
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
            return Page();
        }

        [BindProperty]
        public Lescai_Daniela_Lab2.Models.Authors Authors { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Author.Add(Authors);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
