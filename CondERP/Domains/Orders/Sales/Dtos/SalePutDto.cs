using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Orders.Sales.Dtos
{
  public class SalePutDto
  {
    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(OrderStatus), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public OrderStatus Status { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Currency, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public decimal Price { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
