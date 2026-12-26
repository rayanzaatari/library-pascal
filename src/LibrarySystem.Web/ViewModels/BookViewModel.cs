using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class BookViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select an author.")]
    public int AuthorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Opening copies cannot be negative.")]
    public int OpeningCopies { get; set; }
}