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
    public class IndexModel : PageModel
    {
        private readonly Lescai_Daniela_Lab2.Data.BookContext _context;

        public IndexModel(Lescai_Daniela_Lab2.Data.BookContext context)
        {
            _context = context;
        }

        public IList<Lescai_Daniela_Lab2.Models.Authors> Authors { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Authors = await _context.Author.ToListAsync();
        }
    }
}
