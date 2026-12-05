using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lescai_Daniela_Lab2.Data;
using Lescai_Daniela_Lab2.Models;
using Lescai_Daniela_Lab2.ViewModels;
using Humanizer;

namespace Lescai_Daniela_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Lescai_Daniela_Lab2.Data.BookContext _context;

        public IndexModel(Lescai_Daniela_Lab2.Data.BookContext context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(i => i.BookCategories)
                    .ThenInclude(c => c.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;

                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                CategoryData.Books = category.BookCategories
                    .Select(s => s.Book);
            }
        }
    }
}
