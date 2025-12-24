using CondERP.Data;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Packaging.Services
{
  public class PackagingGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : IPackagingGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<PackagingModel> GetPackagingModelByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <PackagingModel> from database if found, otherwise throw exception.
      return await _dataContext.Packagings.SingleOrDefaultAsync(p => EF.Functions.Like(p.PublicId, packagingPublicId), cancellationToken)
        ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeUser"], packagingPublicId]);
    }
  }
}
