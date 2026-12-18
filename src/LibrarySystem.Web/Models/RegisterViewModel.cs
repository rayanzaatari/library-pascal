using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Validation_Required"), StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Account_FullName")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required"), EmailAddress(ErrorMessage = "Validation_Email")]
    [Display(Name = "Account_Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required"), DataType(DataType.Password)]
    [Display(Name = "Account_Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required"), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Validation_Compare")]
    [Display(Name = "Account_ConfirmPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;
}