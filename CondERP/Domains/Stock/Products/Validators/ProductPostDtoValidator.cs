using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Resources.Languages;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Products.Validators
{
  public class ProductPostDtoValidator : AbstractValidator<ProductPostDto>
  {
    private readonly IStringLocalizer<Language> _stringLocalizer;

    public ProductPostDtoValidator(IStringLocalizer<Language> stringLocalizer)
    {
      _stringLocalizer = stringLocalizer;

      RuleFor(s => s.ExpirationDate)
        .GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow))
        .WithMessage(_stringLocalizer["PastDateError"]);
    }
  }
}
