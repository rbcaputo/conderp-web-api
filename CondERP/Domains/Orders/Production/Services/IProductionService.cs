using CondERP.Domains.Orders.Production.Dtos;

namespace CondERP.Domains.Orders.Production.Services
{
  public interface IProductionService
  {
    // Http Post, Put and Delete methods.
    public Task<ProductionGetDto> AddProductionAsync(ProductionPostDto productionPostDto, CancellationToken cancellationToken);
    public Task UpdateProductionByPublicIdAsync(string productionPublicId, ProductionPutDto productionPutDto, CancellationToken cancellationToken);
    public Task RemoveProductionByPublicIdAsync(string productionPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single result.
    public Task<ProductionGetDto> GetProductionByPublicIdAsync(string productionPublicId, CancellationToken cancellationToken);
    // List result.
    public Task<List<ProductionGetDto>> GetAllProductionsAsync(CancellationToken cancellationToken);
  }
}
