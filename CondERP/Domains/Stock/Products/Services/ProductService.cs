using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Stock.Organics.Services;
using CondERP.Domains.Stock.Packaging.Services;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Domains.Stock.Products.Mappers;
using CondERP.Domains.Stock.Products.Models;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Products.Services
{
  public class ProductService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<ProductService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    IOrganicGetterService organicGetterService,
    IPackagingGetterService packagingGetterService
  ) : IProductService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.ProductionManager, UserType.SaleManager, UserType.ProductionAgent, UserType.SaleAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Product;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<ProductGetDto> AddProductAsync(ProductPostDto productPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <ProductModel> to database async | DTO: {@ProductPostDto}", _sessionEmail, productPostDto);

        // Map {productPostDto} to new <ProductModel>.
        ProductModel productModel = ProductMapper.MapProductPostDtoToModel(
          productPostDto,
          await organicGetterService.GetOrganicModelByPublicIdAsync(productPostDto.OrganicPublicId, cancellationToken),
          await packagingGetterService.GetPackagingModelByPublicIdAsync(productPostDto.PackagingPublicId, cancellationToken)
        );

        // Add {productModel} to database and commmit changes.
        await dataContext.Products.AddAsync(productModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <ProductModel> to database async | MODEL: {@ProductModel} | DTO: {@ProductPostDto}",
          _sessionEmail,
          productModel,
          productPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          productModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeProduct"], productModel.PublicId],
          productModel.Notes
        ), cancellationToken);

        return ProductMapper.MapProductModelToGetDto(productModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddProductAsync(ProductPostDto) | DTO: {@ProductPostDto}", _typeGetter(e), productPostDto);
        throw;
      }
    }

    public async Task UpdateProductByPublicIdAsync(string productPublicId, ProductPutDto productPutDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProductModel> from database if found.
        ProductModel productModel = await GetProductModelByPublicIdAsync(productPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning(
          "{SessionEmail} attempting to update <ProductModel> in database by [PublicId] async | DTO: {@ProductPutDto} | MODEL: {@ProductModel}",
          _sessionEmail,
          productPutDto,
          productModel
        );

        // Map {productPutDto} to existing <ProductModel> and commit database changes.
        ProductMapper.MapProductPutDtoToModel(productPutDto, productModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully updated <ProductModel> in database by [PublicId] async | MODEL: {@ProductModel} | DTO: {@ProductPutDto}",
          _sessionEmail,
          productModel,
          productPutDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          productModel.PublicId,
          stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeProduct"], productModel.PublicId],
          productModel.Notes
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw exception to controller layer.
        logger.LogError(
          e,
          "{ExceptionType} in method UpdateProductByPublicIdAsync(string, ProductPutDto) | PID: {ProductPublicId} | DTO: {@ProductPutDto}",
          _typeGetter(e),
          productPublicId,
          productPutDto
        );
        throw;
      }
    }

    public async Task RemoveProductByPublicIdAsync(string productPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProductModel> from database if found.
        ProductModel productModel = await GetProductModelByPublicIdAsync(productPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <ProductModel> from database by [PublicId] async | MODEL: {@ProductModel}", _sessionEmail, productModel);

        // Remove {productModel} from database and commit changes.
        dataContext.Products.Remove(productModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully removed <ProductModel> from database by [PublicId] async | PID: {ProductPublicId}",
          _sessionEmail,
          productPublicId
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          productPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeProduct"], productPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveProductByPublicIdAsync(string) | PID: {ProductPublicId}", _typeGetter(e), productPublicId);
        throw;
      }
    }

    // Http Get requests.
    // Single result.
    public async Task<ProductGetDto> GetProductByPublicIdAsync(string productPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProducModel> from database if found and map to new <ProductGetDto>.
        return ProductMapper.MapProductModelToGetDto(await GetProductModelByPublicIdAsync(productPublicId, cancellationToken));
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetProductByPublicIdAsync(string) | PID: {ProductPublicId}", _typeGetter(e), productPublicId);
        throw;
      }
    }
    // List result.
    public async Task<List<ProductGetDto>> GetAllProductsAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <ProductModel> from database and map to new <ProductGetDto> list.
        return await dataContext.Products
         .Include(p => p.Organic)
         .Include(p => p.Packaging)
         .Select(p => ProductMapper.MapProductModelToGetDto(p))
         .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllProductsAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<ProductModel> GetProductModelByPublicIdAsync(string productPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <ProductModel> from database if found, otherwise throw exception.
      return await dataContext.Products
       .Include(p => p.Organic)
       .Include(p => p.Packaging)
       .SingleOrDefaultAsync(p => EF.Functions.Like(p.PublicId, productPublicId), cancellationToken)
         ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeProduct"], productPublicId]);
    }
  }
}
