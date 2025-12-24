using CondERP.Domains.Stock.Products.Models;

namespace CondERP.Domains.Stock.Products.Services
{
  public interface IProductGetterService
  {
    public Task<ProductModel> GetProductModelByPublicIdAsync(string productPublicId, CancellationToken cancellationToken);
  }
}
