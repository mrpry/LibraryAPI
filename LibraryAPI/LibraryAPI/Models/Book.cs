using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Range(0, int.MaxValue)]
        public int Year { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public ICollection<Copy> Copies { get; set; }
    }
}
