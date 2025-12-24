using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Domains.Orders.Buys.Models;

namespace CondERP.Domains.Orders.Buys.Services
{
  public interface IBuyService
  {
    // Http Post, Put and Delete methods.
    public Task<BuyGetDto> AddBuyAsync(BuyPostDto buyPostDto, CancellationToken cancellationToken);
    public Task UpdateBuyByPublicIdAsync(string buyPublicId, BuyPutDto buyPutDto, CancellationToken cancellationToken);
    public Task RemoveBuyByPublicIdAsync(string buyPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<BuyGetDto> GetBuyByPublicIdAsync(string buyPublicId, CancellationToken cancellationToken);
    // List results.
    public Task<List<BuyGetDto>> GetAllBuysAsync(CancellationToken cancellationToken);
  }
}
