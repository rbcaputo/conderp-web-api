using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Companies.Customers.Services;
using CondERP.Domains.Orders.Sales.Dtos;
using CondERP.Domains.Orders.Sales.Mappers;
using CondERP.Domains.Orders.Sales.Models;
using CondERP.Domains.Stock.Products.Services;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Orders.Sales.Services
{
  public class SaleService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<SaleService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    ICustomerGetterService customerGetterService,
    IProductGetterService productGetterService
  ) : ISaleService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.SaleManager, UserType.SaleAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Sale;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<SaleGetDto> AddSaleAsync(SalePostDto salePostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <SaleModel> to database async | DTO: {@SalePostDto}", _sessionEmail, salePostDto);

        // Map {salePostDto} to new <SaleModel>.
        SaleModel saleModel = SaleMapper.MapSalePostDtoToModelAsync(
          salePostDto,
          _sessionName,
          await customerGetterService.GetCustomerModelByPublicIdAsync(salePostDto.CustomerPublicId, cancellationToken),
          await productGetterService.GetProductModelByPublicIdAsync(salePostDto.ProductPublicId, cancellationToken)
        );

        // Add {saleModel} to database and commit changes.
        await dataContext.Sales.AddAsync(saleModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <SaleModel> to database async | MODEL: {@SaleModel} | DTO: {@SalePostDto}",
          _sessionEmail,
          saleModel,
          salePostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          saleModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeSale"], saleModel.PublicId],
          saleModel.Notes
        ), cancellationToken);

        return SaleMapper.MapSaleModelToGetDto(saleModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddSaleAsync(SalePostDto) | DTO: {@SalePutDto}", _typeGetter(e), salePostDto);
        throw;
      }
    }

    public async Task UpdateSaleByPublicIdAsync(string salePublicId, SalePutDto salePutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SaleModel> from database if found.
        SaleModel saleModel = await GetSaleModelByPublicIdAsync(salePublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <SaleModel> in database by [PublicId] async | DTO: {@SalePutDto} | MODEL: {@SaleModel}",
          _sessionEmail,
          salePutDto,
          saleModel
        );

        // Map {salePutDto} to existing <SaleModel> and commit database changes.
        SaleMapper.MapSalePutDtoToModel(salePutDto, saleModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <SaleModel> in database by [PublicId] async | MODEL: {@SaleModel} | DTO: {@SaleOrderPutDto}",
          _sessionEmail,
          saleModel,
          salePutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          saleModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeSale"], saleModel.PublicId],
          saleModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method UpdateSaleByPublicIdAsync(string, SalePutDto) | PID: {SalePublicId} | {@SalePutDto}.", _typeGetter(e), salePublicId, salePutDto);
        throw;
      }
    }

    public async Task RemoveSaleByPublicIdAsync(string salePublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SaleModel> from database if found.
        SaleModel saleModel = await GetSaleModelByPublicIdAsync(salePublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <SaleModel> from database by [PublicId] async | MODEL: {@SaleModel}", _sessionEmail, saleModel);

        // Remove {saleModel} from database and commit changes.
        dataContext.Sales.Remove(saleModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully removed <SaleModel> from database by [PublicId] async | PID: {SalePublicId}", _sessionEmail, salePublicId);

        // Broadcast notification to domain group.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          salePublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeSale"], salePublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveSaleByPublicIdAsync(string) | PID: {SalePublicId}", _typeGetter(e), salePublicId);
        throw;
      }
    }

    // Http Get requests.
    // Single results.
    public async Task<SaleGetDto> GetSaleByPublicIdAsync(string salePublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <SaleModel> from database if found and map to new <SaleGetDto>, otherwise throw exception.
        return await dataContext.Sales
          .Include(s => s.Customer)
          .Include(s => s.Product)
          .Select(s => SaleMapper.MapSaleModelToGetDto(s))
          .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, salePublicId), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeSale"], salePublicId]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetSaleByPublicIdAsync(string) | PID: {SalePublicId}", _typeGetter(e), salePublicId);
        throw;
      }
    }
    // List results.
    public async Task<List<SaleGetDto>> GetAllSalesAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <SaleModel> from database and map to new <SaleGetDto>.
        return await dataContext.Sales
          .Include(s => s.Customer)
          .Include(s => s.Product)
          .Select(s => SaleMapper.MapSaleModelToGetDto(s))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllSalesAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<SaleModel> GetSaleModelByPublicIdAsync(string salePublicId, CancellationToken cancellationToken)
    {
      // Retrieve <SaleModel> from database if found, otherwise throw exception.
      return await dataContext.Sales.SingleOrDefaultAsync(u => EF.Functions.Like(u.PublicId, salePublicId), cancellationToken)
        ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeSale"], salePublicId]);
    }
  }
}
