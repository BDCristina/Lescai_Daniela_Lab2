
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lescai_Daniela_Lab2.Models
{
    public class Book
    {
        public int id { get; set; }

        [Display(Name = "Book Title")]
        public string Title { get; set; }

        // public string Author { get; set; } initial

        public int? AuthorsID { get; set; }

        [ForeignKey(nameof(AuthorsID))]
        public Authors? Author { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? PublisherID { get; set; }

        public Publisher? Publisher { get; set; }

        public ICollection<Borrowing>? Borrowings { get; set; }
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}