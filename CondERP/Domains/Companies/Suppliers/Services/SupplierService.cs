using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Domains.Companies.Suppliers.Mappers;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Companies.Suppliers.Services
{
  public class SupplierService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<SupplierService> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ISupplierService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.BuyManager, UserType.BuyAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Supplier;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<SupplierGetDto> AddSupplierAsync(SupplierPostPutDto supplierPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <SupplierModel> to database async | DTO: {@SupplierPostDto}", _sessionEmail, supplierPostDto);

        // Map <SupplierPostPutDto> to new <SupplierModel>.
        SupplierModel supplierModel = SupplierMapper.MapSupplierPostDtoToModel(supplierPostDto);

        // Add {supplierModel} to database and save changes.
        await dataContext.Suppliers.AddAsync(supplierModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <SupplierModel> to database async | MODEL: {@SupplierModel} | DTO: {@SupplierPostDto}",
          _sessionEmail,
          supplierModel,
          supplierPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          supplierModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeSupplier"], supplierModel.PublicId],
          supplierModel.Notes
        ), cancellationToken);

        return SupplierMapper.MapSupplierModelToGetDto(supplierModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddSupplierAsync(SupplierPostPutDto) | DTO: {@SupplierPostDto}", _typeGetter(e), supplierPostDto);
        throw;
      }
    }

    public async Task UpdateSupplierByPublicIdAsync(string supplierPublicId, SupplierPostPutDto supplierPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SupplierModel> from database if found.
        SupplierModel supplierModel = await GetSupplierModelByPublicIdAsync(supplierPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <SupplierModel> in database by [PublicId] async | DTO: {@SupplierPutDto} | MODEL: {@SupplierModel}",
          _sessionEmail,
          supplierPutDto,
          supplierModel
        );

        // Map {supplierPutDto} to existing <SupplierModel> and save database changes.
        SupplierMapper.MapSupplierPutDtoToModel(supplierPutDto, supplierModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <SupplierModel> in database by [PublicId] async | MODEL: {@SupplierModel} | DTO: {@SupplierPutDto}",
          _sessionEmail,
          supplierModel,
          supplierPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          supplierModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeSupplier"], supplierModel.PublicId],
          supplierModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method UpdateSupplierByPublicIdAsync(string, SupplierPostPutDto) | PID: {SupplierPublicId} | DTO: {@SupplierPutDto}",
          _typeGetter(e),
          supplierPublicId,
          supplierPutDto
        );
        throw;
      }
    }

    public async Task RemoveSupplierByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SupplierModel> from database if found.
        SupplierModel supplierModel = await GetSupplierModelByPublicIdAsync(supplierPublicId, cancellationToken);

        // Log attempted database operation.
        logger.LogWarning("{SessionEmail} attempting to remove <SupplierModel> from database by [PublicId] async | MODEL: {@SupplierModel}", _sessionEmail, supplierModel);

        // Remove {supplierModel} from database and save changes.
        dataContext.Suppliers.Remove(supplierModel!);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully removed <SupplierModel> from database by [PublicId] async | PID: {SupplierPublicId}", _sessionEmail, supplierPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          supplierPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeSupplier"], supplierPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveSupplierByPublicIdAsync(string) | PID: {SupplierPublicId}", _typeGetter(e), supplierPublicId);
        throw;
      }
    }

    // Http Get methods.
    // Single results.
    public async Task<SupplierGetDto> GetSupplierByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SupplierModel> from database if found and map to new <SupplierGetDto>, otherwise throw exception.
        return await dataContext.Suppliers
          .Select(s => SupplierMapper.MapSupplierModelToGetDto(s))
          .SingleOrDefaultAsync(s => EF.Functions.Like(s.PublicId, supplierPublicId), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeSupplier"], supplierPublicId]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetSupplierByPublicIdAsync(string) | PID: {SupplierPublicId}", _typeGetter(e), supplierPublicId);
        throw;
      }
    }

    public async Task<SupplierGetDto> GetSupplierByCnpjAsync(string supplierCnpj, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SupplierModel> from database if found and map to new <SupplierGetDto>, otherwise throw exception.
        return await dataContext.Suppliers
          .Select(s => SupplierMapper.MapSupplierModelToGetDto(s))
          .SingleOrDefaultAsync(s => EF.Functions.Like(s.Cnpj, supplierCnpj), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeSupplier"], supplierCnpj]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetSupplierByCnpjAsync(string) | CNPJ: {SupplierCnpj}", _typeGetter(e), supplierCnpj);
        throw;
      }
    }
    // List results.
    public async Task<List<SupplierGetDto>> GetAllSuppliersAsync(CancellationToken cancellationToken)
    {
      try
      {
        return await dataContext.Suppliers
          .Select(s => SupplierMapper.MapSupplierModelToGetDto(s))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType}, in method GetAllSuppliersAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<SupplierModel> GetSupplierModelByPublicIdAsync(string supplierPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <SupplierModel> from database if found, otherwise throw exception.
      return await dataContext.Suppliers.SingleOrDefaultAsync(s => EF.Functions.Like(s.PublicId, supplierPublicId), cancellationToken)
        ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeSupplier"], supplierPublicId]);
    }
  }
}
