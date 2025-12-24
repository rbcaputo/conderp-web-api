using CondERP.Domains.Orders.Sales.Dtos;

namespace CondERP.Domains.Orders.Sales.Services
{
  public interface ISaleService
  {
    // Http Post, Put and Delete methods.
    public Task<SaleGetDto> AddSaleAsync(SalePostDto salePostDto, CancellationToken cancellationToken);
    public Task UpdateSaleByPublicIdAsync(string salePublicId, SalePutDto salePutDto, CancellationToken cancellationToken);
    public Task RemoveSaleByPublicIdAsync(string salePublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<SaleGetDto> GetSaleByPublicIdAsync(string salePublicId, CancellationToken cancellationToken);
    // List results.
    public Task<List<SaleGetDto>> GetAllSalesAsync(CancellationToken cancellationToken);
  }
}
