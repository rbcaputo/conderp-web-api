using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Suppliers.Services;
using CondERP.Domains.Stock.Packaging.Dtos;
using CondERP.Domains.Stock.Packaging.Mappers;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Services;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Packaging.Services
{
  public class PackagingService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<ProductService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    ISupplierGetterService supplierGetterService
  ) : IPackagingService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.ProductionManager, UserType.ProductionAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Packaging;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<PackagingGetDto> AddPackagingAsync(PackagingPostDto packagingPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <PackageModel> to database async | DTO: {@PackagingPostDto}", _sessionEmail, packagingPostDto);

        // Map {packagingPostDto} to new <PackageModel>.
        PackagingModel packagingModel = PackagingMapper.MapPackagingPostDtoToModelAsync(
          packagingPostDto,
          await supplierGetterService.GetSupplierModelByPublicIdAsync(packagingPostDto.SupplierPublicId, cancellationToken)
        );

        // Add {packagingModel} to database and commit changes.
        await dataContext.Packagings.AddAsync(packagingModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <PackagingModel> to database async | MODEL: {@PackagingModel} | DTO: {@PackagingPostDto}",
          _sessionEmail,
          packagingModel,
          packagingPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          packagingModel.PublicId,
          stringLocalizer["EntityPostNotificiation", stringLocalizer["EntityTypePackaging"], packagingModel.PublicId],
          packagingModel.Notes
        ), cancellationToken);

        return PackagingMapper.MapPackagingModelToGetDto(packagingModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddPackagingAsync(PackagingPostDto) | DTO: {@PackagingPostDto}", _typeGetter(e), packagingPostDto);
        throw;
      }
    }

    public async Task UpdatePackagingByPublicIdAsync(string packagingPublicId, PackagingPutDto packagingPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <PackagingModel> from database if found.
        PackagingModel packagingModel = await GetPackagingModelByPublicIdAsync(packagingPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <PackagingModel> in database by [PublicId] async | DTO: {@PackagingPostDto} | MODEL: {@PackagingModel}",
          _sessionEmail,
          packagingPutDto,
          packagingModel
        );

        // Map {packagingPutDto} to existing <PackagingModel> and commit database changes.
        PackagingMapper.MapPackagingPutDtoToModel(packagingPutDto, packagingModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <PackagingModel> in database by [PublicId] async | MODEL: {@PackagingModel} | DTO: {@PackagingPutDto}",
          _sessionEmail,
          packagingModel,
          packagingPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          packagingModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypePackaging"], packagingModel.PublicId],
          packagingModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method UpdatePackagingByPublicIdAsync(string, PackagingPutDto) | PID: {PackagingPublicId} | DTO: {@PackagingPutDto}",
          _typeGetter(e),
          packagingPublicId,
          packagingPutDto
        );
        throw;
      }
    }

    public async Task RemovePackagingByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <PackagingModel> from database if found.
        PackagingModel packagingModel = await GetPackagingModelByPublicIdAsync(packagingPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <PackagingModel> from database by [PublicId] async | MODEL: {@PackagingModel}", _sessionEmail, packagingModel);

        // Remove {packagingModel} from database and commit changes.
        dataContext.Packagings.Remove(packagingModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully removed <PackagingModel> from database by [PublicId] async | PID: {PackagingPublicId}",
          _sessionEmail,
          packagingPublicId
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          packagingPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypePackaging"], packagingPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemovePackagingByPublicId(string) | PID: {PackagingPublicId}", _typeGetter(e), packagingPublicId);
        throw;
      }
    }

    // Http Get requests.
    // Single results.
    public async Task<PackagingGetDto> GetPackagingByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <PackagingModel> from database if found and map to new <PackagingGetDto>.
        return PackagingMapper.MapPackagingModelToGetDto(await GetPackagingModelByPublicIdAsync(packagingPublicId, cancellationToken));
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetPackagingByPublicIdAsync(string) | PID: {PackagingPublicId}", _typeGetter(e), packagingPublicId);
        throw;
      }
    }
    // List results.
    public async Task<List<PackagingGetDto>> GetAllPackagingsAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <PackagingModel> from database and map to new <PackagingGetDto> list.
        return await dataContext.Packagings
          .Include(p => p.Supplier)
          .Select(p => PackagingMapper.MapPackagingModelToGetDto(p))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllPackagingsAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<PackagingModel> GetPackagingModelByPublicIdAsync(string packagingPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <PackagingModel> from database if found, otherwise throw exception.
      return await dataContext.Packagings
        .Include(p => p.Supplier)
        .SingleOrDefaultAsync(p => EF.Functions.Like(p.PublicId, packagingPublicId), cancellationToken)
          ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypePackaging"], packagingPublicId]);
    }
  }
}
