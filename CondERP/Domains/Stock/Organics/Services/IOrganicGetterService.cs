using CondERP.Domains.Stock.Organics.Models;

namespace CondERP.Domains.Stock.Organics.Services
{
  public interface IOrganicGetterService
  {
    public Task<OrganicModel> GetOrganicModelByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken);
  }
}
