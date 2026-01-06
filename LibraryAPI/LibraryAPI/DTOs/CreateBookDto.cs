using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; }

        [Range(0, int.MaxValue)]
        public int Year { get; set; }

        [Required]
        public int AuthorId { get; set; }
    }
}
