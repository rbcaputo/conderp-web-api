using CondERP.Domains.Stock.Organics.Dtos;

namespace CondERP.Domains.Stock.Organics.Services
{
  public interface IOrganicService
  {
    // Http Post, Put and Delete methods.
    public Task<OrganicGetDto> AddOrganicAsync(OrganicPostDto organicPostDto, CancellationToken cancellationToken);
    public Task UpdateOrganicByPublicIdAsync(string organicPublicId, OrganicPutDto organicPutDto, CancellationToken cancellationToken);
    public Task RemoveOrganicByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<OrganicGetDto> GetOrganicByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken);
    // List results.
    public Task<List<OrganicGetDto>> GetAllOrganicsAsync(CancellationToken cancellationToken);
  }
}
