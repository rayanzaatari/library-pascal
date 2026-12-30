using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class CreateLibrarianViewModel
{
    [Required(ErrorMessage = "Validation_FullNameRequired")]
    [StringLength(100, ErrorMessage = "Validation_FullNameMaxLength")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_EmailRequired")]
    [EmailAddress(ErrorMessage = "Validation_InvalidEmail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_PasswordRequired")]
    [DataType(DataType.Password)]
    [MinLength(8, ErrorMessage = "Validation_PasswordMinLength")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_ConfirmPasswordRequired")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Validation_PasswordMismatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}