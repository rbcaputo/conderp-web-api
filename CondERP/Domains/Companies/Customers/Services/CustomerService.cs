using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Customers.Dtos;
using CondERP.Domains.Companies.Customers.Mappers;
using CondERP.Domains.Companies.Customers.Models;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Companies.Customers.Services
{
  public class CustomerService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<CustomerService> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ICustomerService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.SaleManager, UserType.SaleAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Customer;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<CustomerGetDto> AddCustomerAsync(CustomerPostPutDto customerPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <CustomerModel> to database async | DTO: {@CustomerPostDto}", _sessionEmail, customerPostDto);

        // Map <CustomerPostPutDto> to new <CustomerModel>.
        CustomerModel customerModel = CustomerMapper.MapCustomerPostDtoToModel(customerPostDto);

        // Add {customerModel} to database and commit changes.
        await dataContext.Customers.AddAsync(customerModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{UserEmail} successfully added new <CustomerModel> to database async | MODEL: {@CustomerModel} | DTO: {@CustomerPostDto}",
          _sessionEmail,
          customerModel,
          customerPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          customerModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeCustomer"], customerModel.PublicId],
          customerModel.Notes
        ), cancellationToken);

        return CustomerMapper.MapCustomerModelToGetDto(customerModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddCustomerAsync(CustomerPostPutDto) | DTO: {@CustomerPostDto}", _typeGetter(e), customerPostDto);
        throw;
      }
    }

    public async Task UpdateCustomerByPublicIdAsync(string customerPublicId, CustomerPostPutDto customerPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <CustomerModel> from database if found.
        CustomerModel customerModel = await GetCustomerModelByPublicIdAsync(customerPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{UserEmail} attempting to update <CustomerModel> in database by [PublicId] async | DTO: {@CustomerPutDto} | MODEL: {@CustomerModel}",
          _sessionEmail,
          customerPutDto,
          customerModel
        );

        // Map {customerPutDto} to existing <CustomerModel> and commit database changes.
        CustomerMapper.MapCustomerPutDtoToModel(customerPutDto, customerModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{UserEmail} Successfully updated <CustomerModel> in database by [PublicId] async | MODEL: {@CustomerModel} | DTO: {@CustomerPutDto}",
          _sessionEmail,
          customerModel,
          customerPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          customerModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeCustomer"], customerModel.PublicId],
          customerModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method UpdateCustomerByPublicIdAsync(string, CustomerPostPutDto) | PID: {CustomerPublicId} | DTO: {@CustomerPutDto}",
          _typeGetter(e),
          customerPublicId,
          customerPutDto
        );
        throw;
      }
    }

    public async Task RemoveCustomerByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <CustomerModel> from database if found.
        CustomerModel customerModel = await GetCustomerModelByPublicIdAsync(customerPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{UserEmail} attempting to remove <CustomerModel> from database by [PublicId] async | MODEL: {@CustomerModel}", _sessionEmail, customerModel);

        // Remove {customerModel} from database and commit changes.
        dataContext.Customers.Remove(customerModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{UserEmail} successfully removed <CustomerModel> from database by [PublicId] async | PID: {CustomerPublicId}", _sessionEmail, customerPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          customerPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeCustomer"], customerPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveCustomerByPublicIdAsync(string) | PID: {CustomerPublicId}", _typeGetter(e), customerPublicId);
        throw;
      }
    }

    // Http Get methods.
    // Single results.
    public async Task<CustomerGetDto> GetCustomerByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <CustomerModel> from database if found and map to new <CustomerGetDto>.
        return CustomerMapper.MapCustomerModelToGetDto(await GetCustomerModelByPublicIdAsync(customerPublicId, cancellationToken));
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetCustomerByPublicIdAsync(string) | PID: {CustomerPublicId}", _typeGetter(e), customerPublicId);
        throw;
      }
    }

    public async Task<CustomerGetDto> GetCustomerByCnpjAsync(string customerCnpj, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <CustomerModel> from database if found and map to new <CustomerGetDto>, otherwise throw exception.
        return await dataContext.Customers
          .Select(c => CustomerMapper.MapCustomerModelToGetDto(c))
          .SingleOrDefaultAsync(c => EF.Functions.Like(c.Cnpj, customerCnpj), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeCustomer"], customerCnpj]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetCustomerByCnpjAsync(string) | CNPJ: {CustomerCnpj}", _typeGetter(e), customerCnpj);
        throw;
      }
    }
    // List results.
    public async Task<List<CustomerGetDto>> GetAllCustomersAsync(CancellationToken cancellationToken)
    {
      try
      {
        return await dataContext.Customers
          .Select(c => CustomerMapper.MapCustomerModelToGetDto(c))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType}, in method GetAllCustomersAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<CustomerModel> GetCustomerModelByPublicIdAsync(string customerPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <CustomerModel> from database if found, otherwise throw exception.
      return await dataContext.Customers
        .SingleOrDefaultAsync(c => EF.Functions.Like(c.PublicId, customerPublicId), cancellationToken)
          ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeCustomer"], customerPublicId]);
    }
  }
}
