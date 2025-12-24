using CondERP.Data;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Companies.Suppliers.Services
{
  public class SupplierGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : ISupplierGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<SupplierModel> GetSupplierModelByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <SupplierModel> from database if found, otherwise throw exception.
      return await _dataContext.Suppliers.SingleOrDefaultAsync(s => EF.Functions.Like(s.PublicId, supplierPublicId), cancellationToken)
        ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeSupplier"], supplierPublicId]);
    }
  }
}
