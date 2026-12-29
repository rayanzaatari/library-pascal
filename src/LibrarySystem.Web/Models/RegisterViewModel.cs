using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models;

public class RegisterViewModel
{
    [Display(Name = "Field_FullName")]
    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Field_Email")]
    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_InvalidEmail")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Field_Password")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Field_ConfirmPassword")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Validation_PasswordMismatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}