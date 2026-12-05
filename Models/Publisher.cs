using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lescai_Daniela_Lab2.Models
{
    public  class Publisher
    {
        public int ID { get; set; }
        public string PublisherName { get; set; }

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; }
    }
}