using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs
{
    public class CreateBookDto
    {
        [Required(ErrorMessage = "title is required")]
        [StringLength(200, ErrorMessage = "title can be at most 200 characters")]
        public string Title { get; set; } = "";

        [Range(1,int.MaxValue, ErrorMessage = "Author id must be a valid author id")]
        public int AuthorId { get; set; }

        [Range(1,2100, ErrorMessage = "year must be between 1 and 2100")]
        public int Year { get; set; }
    }
}
