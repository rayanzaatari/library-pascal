using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required"), StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Category_Name")]
    public string Name { get; set; } = string.Empty;
}