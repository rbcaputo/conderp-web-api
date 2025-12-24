using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Domains.Companies.Suppliers.Models;

namespace CondERP.Domains.Companies.Suppliers.Services
{
  public interface ISupplierService
  {
    // Http Post, Put and Delete methods.
    public Task<SupplierGetDto> AddSupplierAsync(SupplierPostPutDto supplierPostDto, CancellationToken cancellationToken);
    public Task UpdateSupplierByPublicIdAsync(string supplierPublicId, SupplierPostPutDto supplierPutDto, CancellationToken cancellationToken);
    public Task RemoveSupplierByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<SupplierGetDto> GetSupplierByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken);
    public Task<SupplierGetDto> GetSupplierByCnpjAsync(string supplierCnpj, CancellationToken cancellationToken);
    // List results.
    public Task<List<SupplierGetDto>> GetAllSuppliersAsync(CancellationToken cancellationToken);
  }
}
