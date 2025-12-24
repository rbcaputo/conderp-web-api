using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Suppliers.Services;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Mappers;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Organics.Services
{
  public class OrganicService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<OrganicService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    ISupplierGetterService supplierGetterService
  ) : IOrganicService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.ProductionManager, UserType.ProductionAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Organic;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<OrganicGetDto> AddOrganicAsync(OrganicPostDto organicPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <OrganicModel> to database async | DTO: {@OrganicPostDto}", _sessionEmail, organicPostDto);

        // Map {organicPostDto} to new <OrganicModel>.
        OrganicModel organicModel = OrganicMapper.MapOrganicPostDtoToModel(
          organicPostDto,
          organicPostDto.SupplierPublicId == null
            ? null
            : await supplierGetterService.GetSupplierModelByPublicIdAsync(organicPostDto.SupplierPublicId, cancellationToken),
          organicPostDto.OrganicPublicId == null
            ? null
            : await GetOrganicModelByPublicIdAsync(organicPostDto.OrganicPublicId, cancellationToken)
        );

        // Add {organicModel} to database and commit changes.
        await dataContext.Organics.AddAsync(organicModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <OrganicModel> to database async | MODEL: {@OrganicModel} | DTO: {@OrganicPostDto}",
          _sessionEmail,
          organicModel,
          organicPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          organicModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeOrganic"], organicModel.PublicId],
          organicModel.Notes
        ), cancellationToken);

        return OrganicMapper.MapOrganicModelToGetDto(organicModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddOrganicAsync(OrganicPostDto) | DTO: {@OrganicPostDto}", _typeGetter(e), organicPostDto);
        throw;
      }
    }

    public async Task UpdateOrganicByPublicIdAsync(string organicPublicId, OrganicPutDto organicPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <OrganicModel> from database if found.
        OrganicModel organicModel = await GetOrganicModelByPublicIdAsync(organicPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <OrganicModel> in database by [PublicId] async | DTO: {@OrganicPutDto} | MODEL: {@OrganicModel}",
          _sessionEmail,
          organicPutDto,
          organicModel
        );

        // Map {organicPutDto} to existing {organicModel} and commit database changes.
        OrganicMapper.MapOrganicPutDtoToModel(organicPutDto, organicModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <OrganicModel> in database by [PublicId] async | MODEL: {@OrganicModel} | MODEL: {@OrganicPutDto}",
          _sessionEmail,
          organicModel,
          organicPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          organicModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeOrganic"], organicModel.PublicId],
          organicModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method UpdateOrganicByPublicIdAsync(string, OrganicPutDto) | PID: {OrganicPublicId} | DTO: {@OrganicPutDto}",
          _typeGetter(e),
          organicPublicId,
          organicPutDto
        );
        throw;
      }
    }

    public async Task RemoveOrganicByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <OrganicModel> from database if found.
        OrganicModel organicModel = await GetOrganicModelByPublicIdAsync(organicPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <OrganicModel> from database by [PublicId] async | MODEL: {@OrganicModel}", _sessionEmail, organicModel);

        // Remove {organicModel} from database and commit changes.
        dataContext.Organics.Remove(organicModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation and notify clients.
        logger.LogInformation("{SessionEmail} successfully removed <OrganicModel> from database by [PublicId] async | PID {OrganicPublicId}", _sessionEmail, organicPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          organicPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeOrganic"], organicPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveOrganicByPublicIdAsync(string) | PID: {OrganicPublicId}", _typeGetter(e), organicPublicId);
        throw;
      }
    }

    // Http Get methods.
    // Single results.
    public async Task<OrganicGetDto> GetOrganicByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <OrganicModel> from database if found and map to new <OrganicGetDto>, otherwise throw exception.
        return await dataContext.Organics
          .Include(o => o.Supplier)
          .Include(o => o.Organic)
          .Select(o => OrganicMapper.MapOrganicModelToGetDto(o))
          .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, organicPublicId), cancellationToken)
             ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeOrganic"], organicPublicId]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetOrganicByPublicIdAsync(string) | PID: {OrganicPublicId}", _typeGetter(e), organicPublicId);
        throw;
      }
    }
    // List results.
    public async Task<List<OrganicGetDto>> GetAllOrganicsAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <OrganicModel> from database and map to new <OrganicGetDto>.
        return await dataContext.Organics
          .Include(o => o.Supplier)
          .Include(o => o.Organic)
          .Select(o => OrganicMapper.MapOrganicModelToGetDto(o))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllOrganicsAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<OrganicModel> GetOrganicModelByPublicIdAsync(string organicPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <OrganicModel> from database if found, otherwise throw exception.
      return await dataContext.Organics
        .Include(o => o.Supplier)
        .Include(o => o.Organic)
        .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, organicPublicId), cancellationToken)
          ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeOrganic"], organicPublicId]);
    }
  }
}
