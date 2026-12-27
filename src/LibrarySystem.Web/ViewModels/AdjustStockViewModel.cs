using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class AdjustStockViewModel
{
    public int BookId { get; set; }

    public string BookTitle { get; set; } = string.Empty;

    [Required]
    [Range(-10000, 10000,
        ErrorMessage = "StockQuantityRange")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "StockReasonRequired")]
    [StringLength(500,
        ErrorMessage = "StockReasonMaxLength")]
    public string Reason { get; set; } = string.Empty;
}