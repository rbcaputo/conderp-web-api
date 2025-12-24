using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Orders.Sales.Dtos
{
  public class SalePostDto
  {
    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string ProductPublicId { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string CustomerPublicId { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Currency, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public decimal Price { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
