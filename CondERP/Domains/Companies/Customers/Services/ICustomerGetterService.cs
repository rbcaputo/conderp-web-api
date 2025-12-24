using CondERP.Domains.Companies.Customers.Models;

namespace CondERP.Domains.Companies.Customers.Services
{
  public interface ICustomerGetterService
  {
    public Task<CustomerModel> GetCustomerModelByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken);
  }
}
