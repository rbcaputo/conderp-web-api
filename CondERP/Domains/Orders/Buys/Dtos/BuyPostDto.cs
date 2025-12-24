using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Orders.Buys.Dtos
{
  public class BuyPostDto
  {
    private double _amount;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(BuyType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public BuyType BuyType { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    public int BuySubtype { get; set; }

    [EnumDataType(typeof(OrganicSubtype), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public OrganicSubtype? OrganicSubtype { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount
    {
      get => _amount;
      set => _amount = CommonUtilities.FormatAmount(value);
    }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
