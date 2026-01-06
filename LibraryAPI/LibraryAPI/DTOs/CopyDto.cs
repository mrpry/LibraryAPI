namespace LibraryAPI.DTOs
{
    public class CopyDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        // Potentially include BookDto if needed, but keeping it simple for now
    }
}
