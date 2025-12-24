using CondERP.Domains.Stock.Packaging.Dtos;

namespace CondERP.Domains.Stock.Packaging.Services
{
  public interface IPackagingService
  {
    // Http Post, Put and Delete methods.
    public Task<PackagingGetDto> AddPackagingAsync(PackagingPostDto packagingPostDto, CancellationToken cancellationToken);
    public Task UpdatePackagingByPublicIdAsync(string packagingPublicId, PackagingPutDto packagingPutDto, CancellationToken cancellationToken);
    public Task RemovePackagingByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<PackagingGetDto> GetPackagingByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken);
    // List results.
    public Task<List<PackagingGetDto>> GetAllPackagingsAsync(CancellationToken cancellationToken);
  }
}
