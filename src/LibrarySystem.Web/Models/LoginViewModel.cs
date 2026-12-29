using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models;

public class LoginViewModel
{
    [Display(Name = "Field_Email")]
    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_InvalidEmail")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Field_Password")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Field_RememberMe")]
    public bool RememberMe { get; set; }
}