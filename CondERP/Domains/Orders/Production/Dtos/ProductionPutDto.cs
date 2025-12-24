using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Orders.Production.Dtos
{
  public class ProductionPutDto
  {
    private string? _storageCode;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(OrderStatus), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public OrderStatus Status { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string? StorageCode
    {
      get => _storageCode;
      set => _storageCode = CommonUtilities.FormatStorageCode(value);
    }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
