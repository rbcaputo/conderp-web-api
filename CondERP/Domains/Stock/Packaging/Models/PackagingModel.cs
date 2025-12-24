using CondERP.Common.Utilities;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CondERP.Domains.Stock.Packaging.Models
{
  [Table("Packagings")]
  public class PackagingModel
  {
    [Key]
    public int Id { get; private set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string PublicId { get; private set; } = CommonUtilities.GeneratePublicId<PackagingModel>();

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.storageCodePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "StorageCodePatternError")]
    public string? StorageCode { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(PackagingType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public PackagingType PackagingType { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Date, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public DateOnly ReceiptDate { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string? SupplierPublicId { get; set; } = string.Empty;

    [ForeignKey(nameof(SupplierPublicId))]
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public SupplierModel? Supplier { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
