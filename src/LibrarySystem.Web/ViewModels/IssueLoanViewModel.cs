using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class IssueLoanViewModel
{
    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Loan_SelectBookRequired")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Loan_SelectBorrowerRequired")]
    public string BorrowerId { get; set; } = string.Empty;
}