using CondERP.Data;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Organics.Services
{
  public class OrganicGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : IOrganicGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<OrganicModel> GetOrganicModelByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <OrganicModel> from database if found, otherwise throw exception.
      return await _dataContext.Organics
        .Include(o => o.Supplier)
        .Include(o => o.Organic)
        .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, organicPublicId), cancellationToken)
          ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeOrganic"], organicPublicId]);
    }
  }
}
