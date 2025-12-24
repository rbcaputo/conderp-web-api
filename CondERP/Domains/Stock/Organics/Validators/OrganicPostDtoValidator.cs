using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Organics.Validators
{
  public class OrganicPostDtoValidator : AbstractValidator<OrganicPostDto>
  {
    private readonly IStringLocalizer<Language> _stringLocalizer;

    public OrganicPostDtoValidator(IStringLocalizer<Language> stringLocalizer)
    {
      _stringLocalizer = stringLocalizer;

      RuleFor(o => o.SupplierPublicId)
        .NotEmpty()
        .When(o => o.OrganicSubtype == OrganicSubtype.Whole)
        .WithMessage(_stringLocalizer["RequiredRelationshipError"]);

      RuleFor(o => o.OrganicPublicId)
        .NotEmpty()
        .When(o => string.IsNullOrWhiteSpace(o.SupplierPublicId))
        .WithMessage(_stringLocalizer["RequiredRelationshipError"]);

      RuleFor(o => o)
        .Must(o => string.IsNullOrWhiteSpace(o.SupplierPublicId) ||
                   string.IsNullOrWhiteSpace(o.OrganicPublicId))
        .WithMessage(_stringLocalizer["InvalidRelationshipError"]);
    }
  }
}
