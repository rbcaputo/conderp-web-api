using CondERP.Data;
using CondERP.Domains.Companies.Customers.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Companies.Customers.Services
{
  public class CustomerGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : ICustomerGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<CustomerModel> GetCustomerModelByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <CustomerModel> from database if found, otherwise throw exception.
      return await _dataContext.Customers
        .SingleOrDefaultAsync(c => EF.Functions.Like(c.PublicId, customerPublicId), cancellationToken)
          ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeCustomer"], customerPublicId]);
    }
  }
}
