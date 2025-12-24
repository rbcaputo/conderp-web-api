using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Stock.Packaging.Dtos
{
  public class PackagingPutDto
  {
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.storageCodePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "StorageCodePatternError")]
    public string? StorageCode { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
