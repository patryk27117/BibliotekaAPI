using System.ComponentModel.DataAnnotations;

namespace BibliotekaAPI.DTOs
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

    public class CreateCopyDto
    {
        [Required]
        public int BookId { get; set; }
    }
}