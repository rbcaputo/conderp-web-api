using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Companies.Suppliers.Dtos
{
  public class SupplierPostPutDto
  {
    private string? _website;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.companyNamePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "CompanyNamePatternError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.cnpjPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string Cnpj { get; set; } = string.Empty;

    [DataType(DataType.PhoneNumber, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.phonePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string? Phone { get; set; }

    [DataType(DataType.PhoneNumber, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.phonePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string? WhatsApp { get; set; }

    [DataType(DataType.EmailAddress, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string? Email { get; set; }

    [DataType(DataType.Url, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string? Website
    {
      get => _website;
      set => _website = CommonUtilities.FormatWebsiteUrl(value);
    }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.addressPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.numberPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string Number { get; set; } = string.Empty;

    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.addressPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string? Complement { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.addressPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.addressPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.postalCodePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string PostalCode { get; set; } = string.Empty;

    [DataType(DataType.MultilineText, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [StringLength(DataAnnotationParameters.notesMaxLength, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "NotesMaxLengthError")]
    public string? Notes { get; set; }
  }
}
