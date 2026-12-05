using Lescai_Daniela_Lab2.Models;

namespace Lescai_Daniela_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}