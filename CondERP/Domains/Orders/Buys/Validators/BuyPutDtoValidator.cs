using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Resources.Languages;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Orders.Buys.Validators
{
  public class BuyPutDtoValidator : AbstractValidator<BuyPutDto>
  {
    private readonly IStringLocalizer<Language> _stringLocalizer;

    public BuyPutDtoValidator(IStringLocalizer<Language> stringLocalizer)
    {
      _stringLocalizer = stringLocalizer;

      RuleFor(b => b.SupplierPublicId)
       .NotEmpty()
       .When(b => b.Status == OrderStatus.Accepted)
       .WithMessage(_stringLocalizer["RequiredRelationshipError"]);
    }
  }
}
