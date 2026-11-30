using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs
{
    public class UpdateAuthorDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name can be at most 100 characters.")]
        public string Name { get; set; } = "";

        [Range(1, 2100, ErrorMessage = "Birth year must be between 1 and 2100.")]
        public int? BirthYear { get; set; }
    }
}
