using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Suppliers.Services;
using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Domains.Orders.Buys.Mappers;
using CondERP.Domains.Orders.Buys.Models;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Services;
using CondERP.Domains.Stock.Packaging.Dtos;
using CondERP.Domains.Stock.Packaging.Services;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Orders.Buys.Services
{
  public class BuyService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<BuyService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    ISupplierGetterService supplierGetterService,
    IOrganicService organicService,
    IPackagingService packagingService
  ) : IBuyService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.BuyManager, UserType.BuyAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Buy;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<BuyGetDto> AddBuyAsync(BuyPostDto buyPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <BuyModel> to database async | DTO: {@BuyPostDto}", _sessionEmail, buyPostDto);

        // Map {buyPostDto} to new <BuyModel>.
        BuyModel buyModel = BuyMapper.MapBuyPostDtoToModel(buyPostDto, sessionContext.GetSessionName());

        // Add {buyModel} to database and commmit changes.
        await dataContext.Buys.AddAsync(buyModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully added new <BuyModel> to database async | MODEL: {@BuyModel} | DTO: {@BuyPostDto}", _sessionEmail, buyModel, buyPostDto);

        // Broascast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          buyModel.Name,
          _receiverTypes,
          _sendDate,
          _entityType,
          buyModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeBuy"], buyModel.PublicId],
          buyModel.Notes
        ), cancellationToken);

        // Map {buyModel} to new <BuyGetDto>.
        return BuyMapper.MapBuyModelToGetDto(buyModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddBuyAsync(BuyPostDto) | DTO: {@BuyPostDto}", _typeGetter(e), buyPostDto);
        throw;
      }
    }

    public async Task UpdateBuyByPublicIdAsync(string buyPublicId, BuyPutDto buyPutDto, CancellationToken cancellationToken)
    {
      // Wrap database transaction in a single operation.
      await dataContext.Database
        .CreateExecutionStrategy()
        .ExecuteAsync(async ct =>
        {
          await using IDbContextTransaction dbContextTransaction = await dataContext.Database.BeginTransactionAsync(ct);

          try
          {
            // Retrieve <BuyModel> from database if found.
            BuyModel buyModel = await GetBuyModelByPublicIdAsync(buyPublicId, ct);

            // Log attempted operation.
            logger.LogWarning("{SessionEmail} attempting to update <BuyModel> in database by [PublicId] async | DTO: {@BuyPutDto} | MODEL: {@BuyModel}", _sessionEmail, buyPutDto, buyModel);

            // Map {buyPutDto} to {buyModel}.
            BuyMapper.MapBuyPutDtoToModel(
              buyPutDto,
              buyModel,
              buyPutDto.Status == OrderStatus.Open || buyPutDto.Status == OrderStatus.Canceled
                ? null
                : await supplierGetterService.GetSupplierModelByPublicIdAsync(buyPutDto.SupplierPublicId!, ct)
            );

            // If {buyPutDto} [Status] value is "Delivered"...
            if (buyPutDto.Status == OrderStatus.Delivered)
            {
              // ...and {buyModel} [BuyType] value is "Organic", add new <OrganicModel> to database.
              if (buyModel.BuyType == BuyType.Organic && buyPutDto.SupplierPublicId != null)
              {
                OrganicPostDto organicPostDto = new()
                {
                  OrganicType = (OrganicType)buyModel.BuySubtype,
                  OrganicSubtype = (OrganicSubtype)buyModel.OrganicSubtype!,
                  Amount = buyModel.Amount,
                  SupplierPublicId = buyPutDto.SupplierPublicId
                };

                // Add {organicPostDto} to database.
                await organicService.AddOrganicAsync(organicPostDto, ct);
              }

              // ...and {buyModel} [BuyType] value is "Packaging", add new <PackagingModel> to database.
              if (buyModel.BuyType == BuyType.Packaging && buyPutDto.SupplierPublicId != null)
              {
                PackagingPostDto packagingPostDto = new()
                {
                  PackagingType = (PackagingType)buyModel.BuySubtype,
                  Amount = buyModel.Amount,
                  SupplierPublicId = buyPutDto.SupplierPublicId
                };

                // Add {packagingPostDto} to database.
                await packagingService.AddPackagingAsync(packagingPostDto, ct);
              }
            }

            // Commit database changes.
            await dataContext.SaveChangesAsync(ct);
            await dbContextTransaction.CommitAsync(ct);

            // Log successful operation.
            logger.LogInformation("{SessionEmail} auccessfully updated <BuyModel> in database by [PublicId] async | MODEL: {@BuyModel} | DTO: {@BuyPutDto}", _sessionEmail, buyModel, buyPutDto);

            // Broadcast notification to domain groups.
            await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
              _sessionName,
              _receiverTypes,
              _sendDate,
              _entityType,
              buyModel.PublicId,
              stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeBuy"], buyModel.PublicId],
              buyModel.Notes
            ), ct);
          }
          catch (Exception e)
          {
            // Rollback database transaction, log exception and re-throw to controller layer.
            await dbContextTransaction.RollbackAsync(ct);
            logger.LogError(e, "{ExceptionType} in method UpdateBuyByPublicIdAsync(string, BuyPutDto) | PID: {BuyPublicId} | {@BuyPutDto}.", _typeGetter(e), buyPublicId, buyPutDto);
            throw;
          }
        }, cancellationToken);
    }

    public async Task RemoveBuyByPublicIdAsync(string buyPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <BuyModel> from database if found.
        BuyModel buyModel = await GetBuyModelByPublicIdAsync(buyPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <BuyModel> from database by [PublicId] async | MODEL: {@BuyModel}", _sessionEmail, buyModel);

        // Remove {buyModel} from database and save changes.
        dataContext.Buys.Remove(buyModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully removed <BuyModel> from database by [PublicId] async | PID: {BuyPublicId}", _sessionEmail, buyPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          buyPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeBuy"], buyPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetBuyByPublicIdAsync(string) | PID: {BuyPublicId}", _typeGetter(e), buyPublicId);
        throw;
      }
    }

    // Http Get requests.
    // Single results.
    public async Task<BuyGetDto> GetBuyByPublicIdAsync(string buyPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <BuyModel> from database if found and map to new <BuyGetDto>, otherwise throw exception.
        return await dataContext.Buys
          .Include(b => b.Supplier)
          .Select(b => BuyMapper.MapBuyModelToGetDto(b))
          .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, buyPublicId), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeBuy"], buyPublicId]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetBuyByPublicIdAsync(string) | PID: {BuyPublicId}", _typeGetter(e), buyPublicId);
        throw;
      }
    }
    // List results.
    public async Task<List<BuyGetDto>> GetAllBuysAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <BuyModel> from database and map to new <BuyGetDto>.
        return await dataContext.Buys
          .Include(b => b.Supplier)
          .Select(b => BuyMapper.MapBuyModelToGetDto(b))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllBuysAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<BuyModel> GetBuyModelByPublicIdAsync(string buyPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <BuyModel> from database if found, otherwise throw exception.
      return await dataContext.Buys.SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, buyPublicId), cancellationToken)
        ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeBuy"], buyPublicId]);
    }
  }
}
