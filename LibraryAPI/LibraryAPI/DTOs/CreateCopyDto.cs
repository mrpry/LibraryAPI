using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs
{
    public class CreateCopyDto
    {
        [Required]
        public int BookId { get; set; }
    }
}
