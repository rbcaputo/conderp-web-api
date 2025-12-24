using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Orders.Production.Dtos
{
  public class ProductionPostDto
  {
    private string? _storageCode;
    private double _amount;

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string? StorageCode
    {
      get => _storageCode;
      set => _storageCode = CommonUtilities.FormatStorageCode(value);
    }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount
    {
      get => _amount;
      set => _amount = CommonUtilities.FormatAmount(value);
    }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(ProductionType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public ProductionType ProductionType { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string OrganicPublicId { get; set; } = string.Empty;

    // In case <ProductionPostDto> [Type] value is "Product".
    [EnumDataType(typeof(ProductType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public ProductType? ProductType { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string? PackagingPublicId { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
