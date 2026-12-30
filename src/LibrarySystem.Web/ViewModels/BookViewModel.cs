using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class BookViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Book_IsbnRequired")]
    [StringLength(20, ErrorMessage = "Book_IsbnMaxLength")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Book_TitleRequired")]
    [StringLength(200, ErrorMessage = "Book_TitleMaxLength")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Book_AuthorRequired")]
    public int AuthorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Book_CategoryRequired")]
    public int CategoryId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Book_OpeningCopiesInvalid")]
    public int OpeningCopies { get; set; }
}