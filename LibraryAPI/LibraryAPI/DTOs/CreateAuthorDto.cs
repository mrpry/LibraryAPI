using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryAPI.DTOs
{
    public class CreateAuthorDto
    {
        [Required]
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }
        
        [Required]
        [JsonPropertyName("last_name")]
        public string LastName { get; set; }
    }
}
