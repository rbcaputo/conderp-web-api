using CondERP.Common.Utilities;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using System.ComponentModel.DataAnnotations;

namespace CondERP.Domains.Personnel.Users.Dtos
{
  public class UserPostDto
  {
    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.companyNamePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PersonNamePatternError")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.cpfPattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string Cpf { get; set; } = string.Empty;

    [DataType(DataType.PhoneNumber, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.phonePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string? Phone { get; set; }

    [DataType(DataType.PhoneNumber, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    [RegularExpression(DataAnnotationParameters.phonePattern, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "PatternError")]
    public string? WhatsApp { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.EmailAddress, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string Email { get; set; } = string.Empty;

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

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [EnumDataType(typeof(UserType), ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public UserType UserType { get; set; }

    [Required(ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "RequiredError")]
    [DataType(DataType.Text, ErrorMessageResourceType = typeof(Language), ErrorMessageResourceName = "DataTypeError")]
    public string Password { get; set; } = string.Empty;
  }
}
