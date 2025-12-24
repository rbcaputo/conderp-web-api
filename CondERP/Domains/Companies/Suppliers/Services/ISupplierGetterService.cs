using CondERP.Domains.Companies.Suppliers.Models;

namespace CondERP.Domains.Companies.Suppliers.Services
{
  public interface ISupplierGetterService
  {
    public Task<SupplierModel> GetSupplierModelByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken);
  }
}
