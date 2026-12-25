using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class AuthorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required"), StringLength(200, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Author_FullName")]
    public string FullName { get; set; } = string.Empty;
}