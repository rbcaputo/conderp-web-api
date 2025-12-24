using CondERP.Domains.Stock.Packaging.Models;

namespace CondERP.Domains.Stock.Packaging.Services
{
  public interface IPackagingGetterService
  {
    public Task<PackagingModel> GetPackagingModelByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken);
  }
}
