using CondERP.Domains.Stock.Products.Dtos;

namespace CondERP.Domains.Stock.Products.Services
{
  public interface IProductService
  {
    // Http Post, Put and Delete methods.
    public Task<ProductGetDto> AddProductAsync(ProductPostDto productPostDto, CancellationToken cancellationToken);
    public Task UpdateProductByPublicIdAsync(string productPublicId, ProductPutDto productPutDto, CancellationToken cancellationToken);
    public Task RemoveProductByPublicIdAsync(string productPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single result.
    public Task<ProductGetDto> GetProductByPublicIdAsync(string productPublicId, CancellationToken cancellationToken);
    // List result.
    public Task<List<ProductGetDto>> GetAllProductsAsync(CancellationToken cancellationToken);
  }
}
