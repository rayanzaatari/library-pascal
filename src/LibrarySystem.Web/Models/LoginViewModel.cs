using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Validation_Required"), EmailAddress(ErrorMessage = "Validation_Email")]
    [Display(Name = "Account_Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required"), DataType(DataType.Password)]
    [Display(Name = "Account_Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Account_RememberMe")]
    public bool RememberMe { get; set; }
}