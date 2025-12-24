using CondERP.Common.Utilities;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Models;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CondERP.Domains.Orders.Production.Models
{
  [Table("Productions")]
  public class ProductionModel
  {
    [Key]
    public int Id { get; private set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string PublicId { get; set; } = CommonUtilities.GeneratePublicId<ProductionModel>();

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.personNamePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PersonNamePatternError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(ProductionType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public ProductionType ProductionType { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string? StorageCode { get; set; }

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

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string? OrganicPublicId { get; set; }

    [ForeignKey(nameof(OrganicPublicId))]
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public OrganicModel? Organic { get; set; }

    // In case <ProductionPostDto> [ProductionType] value is "Organic".
    public int? ProcessedOrganicId { get; set; }

    [ForeignKey(nameof(ProcessedOrganicId))]
    public OrganicModel? ProcessedOrganic { get; set; }

    // In case <ProductionPostDto> [ProductionType] value is "Product".
    [EnumDataType(typeof(ProductType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public ProductType? ProductType { get; set; }

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.publicIdPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PublicIdPatternError")]
    public string? PackagingPublicId { get; set; }

    [ForeignKey(nameof(PackagingPublicId))]
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public PackagingModel? Packaging { get; set; }

    public int? ProcessedProductId { get; set; }

    [ForeignKey(nameof(ProcessedProductId))]
    public ProductModel? ProcessedProduct { get; set; }

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
