using CondERP.Common.Utilities;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CondERP.Domains.Orders.Buys.Models
{
  [Table("Buys")]
  public class BuyModel
  {
    [Key]
    public int Id { get; private set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string PublicId { get; private set; } = CommonUtilities.GeneratePublicId<BuyModel>();

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.personNamePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PersonNamePatternError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(BuyType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public BuyType BuyType { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    public int BuySubtype { get; set; }

    // In case [BuySubtype] value is "Organic".
    [EnumDataType(typeof(OrganicSubtype), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public OrganicSubtype? OrganicSubtype { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [Range(DataAnnotationParameters.amountMin, DataAnnotationParameters.amountMax, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "AmountMinMaxError")]
    public double Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Date, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public DateOnly OpenDate { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(OrderStatus), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public OrderStatus Status { get; set; }

    [DataType(DataType.Date, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public DateOnly? CloseDate { get; set; }

    public decimal? Price { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string? SupplierPublicId { get; set; }

    [ForeignKey(nameof(SupplierPublicId))]
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public SupplierModel? Supplier { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
