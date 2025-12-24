using CondERP.Domains.Companies.Customers.Dtos;
using CondERP.Domains.Companies.Customers.Models;

namespace CondERP.Domains.Companies.Customers.Services
{
  public interface ICustomerService
  {
    // Http Post, Put and Delete methods.
    public Task<CustomerGetDto> AddCustomerAsync(CustomerPostPutDto customerPostDto, CancellationToken cancellationToken);
    public Task UpdateCustomerByPublicIdAsync(string customerPublicId, CustomerPostPutDto customerPutDto, CancellationToken cancellationToken);
    public Task RemoveCustomerByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken);

    // Http Get methods.
    // Single results.
    public Task<CustomerGetDto> GetCustomerByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken);
    public Task<CustomerGetDto> GetCustomerByCnpjAsync(string customerCnpj, CancellationToken cancellationToken);
    // List results.
    public Task<List<CustomerGetDto>> GetAllCustomersAsync(CancellationToken cancellationToken);
  }
}
