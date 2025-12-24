using CondERP.Domains.Orders.Production.Dtos;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Orders.Production.Validators
{
  public class ProductionPostDtoValidator : AbstractValidator<ProductionPostDto>
  {
    private readonly IStringLocalizer<Language> _stringLocalizer;

    public ProductionPostDtoValidator(IStringLocalizer<Language> stringLocalization)
    {
      _stringLocalizer = stringLocalization;

      RuleFor(p => p.ProductType)
        .NotNull()
        .When(p => p.ProductionType == ProductionType.Product)
        .WithMessage(_stringLocalizer["RequiredError"]);

      RuleFor(p => p.PackagingPublicId)
        .NotEmpty()
        .When(p => p.ProductionType == ProductionType.Product)
        .WithMessage(_stringLocalizer["RequiredRelationshipError"]);

      RuleFor(p => p.PackagingPublicId)
        .Null()
        .When(p => p.ProductionType != ProductionType.Product)
        .WithMessage(_stringLocalizer["InvalidRelationshipError"]);
    }
  }
}
