using CondERP.Common.Services.Session;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Orders.Production.Dtos;
using CondERP.Domains.Orders.Production.Mappers;
using CondERP.Domains.Orders.Production.Models;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Organics.Services;
using CondERP.Domains.Stock.Packaging.Services;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Domains.Stock.Products.Models;
using CondERP.Domains.Stock.Products.Services;
using CondERP.Events;
using CondERP.Events.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using CondERP.Resources.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;
using System.Data;


namespace CondERP.Domains.Orders.Production.Services
{
  public class ProductionService(
    DataContext dataContext,
    IDomainEventDispatcher domainEventDispatcher,
    ISessionContext sessionContext,
    ILogger<ProductionService> logger,
    IStringLocalizer<Language> stringLocalizer,
    // Cross-domain service interfaces.
    IOrganicGetterService organicGetterService,
    IOrganicService organicService,
    IPackagingGetterService packagingGetterService,
    IProductGetterService productGetterService,
    IProductService productService
  ) : IProductionService
  {
    // Notification broadcast domain info.
    private readonly string _sessionEmail = sessionContext.GetSessionEmail().ToUpperInvariant();
    private readonly string _sessionName = sessionContext.GetSessionName();
    private readonly UserType[] _receiverTypes = [UserType.ProductionManager, UserType.ProductionAgent];
    private readonly DateOnly _sendDate = DateOnly.FromDateTime(DateTime.UtcNow);
    private readonly EntityType _entityType = EntityType.Production;
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    // Http Post, Put and Delete methods.
    public async Task<ProductionGetDto> AddProductionAsync(ProductionPostDto productionPostDto, CancellationToken cancellationToken)
    {
      try
      {
        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to add new <ProductionOrderModel> to database async. DTO | {@ProductionOrderPostDto}", _sessionEmail, productionPostDto);

        // Map {productionPostDto} to new <ProductionModel>.
        ProductionModel productionModel = ProductionMapper.MapProductionPostDtoToModelAsync(
          productionPostDto,
          _sessionName,
          await organicGetterService.GetOrganicModelByPublicIdAsync(productionPostDto.OrganicPublicId, cancellationToken),
          productionPostDto.ProductionType != ProductionType.Product
            ? null
            : await packagingGetterService.GetPackagingModelByPublicIdAsync(productionPostDto.PackagingPublicId!, cancellationToken)
        );

        // Add {productionModel} to database and commit changes.
        await dataContext.Productions.AddAsync(productionModel, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation(
          "{SessionEmail} successfully added new <ProductionModel> to database async | MODEL: {@ProductionModel} | DTO: {@ProductionPutDto}",
          _sessionEmail,
          productionModel,
          productionPostDto
        );

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          productionModel.PublicId,
          stringLocalizer["EntityPostNotification", stringLocalizer["EntityTypeProduction"], productionModel.PublicId],
          productionModel.Notes
        ), cancellationToken);

        // Map {productionModel} to new <ProductionGetDto>.
        return ProductionMapper.MapProductionModelToGetDto(productionModel);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method AddProductionAsync(ProductionPostDto) | DTO: {@ProductionPostDto}", _typeGetter(e), productionPostDto);
        throw;
      }
    }

    public async Task UpdateProductionByPublicIdAsync(string productionPublicId, ProductionPutDto productionPutDto, CancellationToken cancellationToken)
    {
      // Wrap database transaction in a single operation.
      IExecutionStrategy executionStrategy = dataContext.Database.CreateExecutionStrategy();

      await dataContext.Database
        .CreateExecutionStrategy()
        .ExecuteAsync(async ct =>
        {
          await using IDbContextTransaction dbContextTransaction = await dataContext.Database.BeginTransactionAsync(ct);

          try
          {
            // Retrieve <ProductionModel> from database if found.
            ProductionModel productionModel = await GetProductionModelByPublicIdAsync(productionPublicId, ct);

            // Log attempted operation.
            logger.LogWarning(
              "{SessionEmail} attempting to update <ProductionModel> in database by [PublicId] async | DTO: {@ProductionPutDto} | MODEL: {@ProductionModel}",
              _sessionEmail,
              productionPutDto,
              productionModel
            );

            // Map {productionPutDto} to {productionModel}.
            ProductionMapper.MapProductionPutDtoToModel(productionPutDto, productionModel);

            // If {productionPutDto} [Status] value is "Delivered"...
            if (productionPutDto.Status == OrderStatus.Delivered)
            {
              // ...and {productionModel} [ProductionType] value is "Organic", add new <OrganicModel> to database.
              if (productionModel.ProductionType == ProductionType.Organic && productionModel.Organic != null)
              {
                OrganicPostDto organicPostDto = new()
                {
                  StorageCode = productionPutDto.StorageCode,
                  OrganicType = productionModel.Organic.OrganicType,
                  OrganicSubtype = productionModel.Organic.OrganicSubtype + 1,
                  Origin = productionModel.Organic.Origin,
                  Amount = productionModel.Amount,
                  OrganicPublicId = productionModel.OrganicPublicId
                };

                // Add {organicPostDto} to database and commit changes.
                OrganicGetDto organicGetDto = await organicService.AddOrganicAsync(organicPostDto, ct);

                // Assign {productionModel} [ProcessedOrganic] values.
                await AssignProcessedOrganicByPublicIdAsync(organicGetDto.PublicId, productionModel, ct);
              }

              // ...and {productionModel} [ProductionType] value is "Product", add new <ProductModel> to database.
              if (productionModel.ProductionType == ProductionType.Product && productionModel.OrganicPublicId != null)
              {
                ProductPostDto productPostDto = new()
                {
                  StorageCode = productionPutDto.StorageCode,
                  ProductType = (ProductType)productionModel.ProductType!,
                  Amount = productionModel.Amount,
                  OrganicPublicId = productionModel.OrganicPublicId,
                  PackagingPublicId = productionModel.Packaging!.PublicId,
                };

                // Add {productPostDto} to database and commit changes.
                ProductGetDto productGetDto = await productService.AddProductAsync(productPostDto, ct);

                // Assign {productionModel} [NewProduct] values.
                await AssignProcessedProductByPublicIdAsync(productGetDto.PublicId, productionModel, ct);
              }
            }

            // TODO: Subtract {productionOrderPutDto} [Amount] value from {productionOrderModel} [SourceSupply].

            // Commit database changes.
            await dataContext.SaveChangesAsync(ct);
            await dbContextTransaction.CommitAsync(ct);

            // Log successful operation.
            logger.LogInformation(
              "{SessionEmail} Successfully updated <ProductionModel> in database by [PublicId] async | MODEL: {@ProductionModel} | DTO: {@ProductionPutDto}",
              _sessionEmail,
              productionModel,
              productionPutDto
            );

            // Broadcast notification to domain groups.
            await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
              _sessionName,
              _receiverTypes,
              _sendDate,
              _entityType,
              productionModel.PublicId,
              stringLocalizer["EntityPutNotification", stringLocalizer["EntityTypeProduction"], productionModel.PublicId],
              productionModel.Notes
            ), ct);
          }
          catch (Exception e)
          {
            // Rollback database transaction, log exception and re-throw to controller layer.
            await dbContextTransaction.RollbackAsync(ct);
            logger.LogError(e, "{ExceptionType} in method UpdateProductionByPublicIdAsync(string, ProductionPutDto) | PID: {ProductionPublicId} | DTO: {@ProductionPutDto}",
              _typeGetter(e), productionPublicId, productionPutDto);
            throw;
          }
        }, cancellationToken);
    }

    public async Task RemoveProductionByPublicIdAsync(string productionPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProductionModel> from database if found.
        ProductionModel productionModel = await GetProductionModelByPublicIdAsync(productionPublicId, cancellationToken);

        // Log attempted operation.
        logger.LogWarning("{SessionEmail} attempting to remove <ProductionModel> from database by [PublicId] async | MODEL: {@ProductionModel}", _sessionEmail, productionModel);

        // Remove {productionModel} from database and commit changes.
        dataContext.Productions.Remove(productionModel);
        await dataContext.SaveChangesAsync(cancellationToken);

        // Log successful operation.
        logger.LogInformation("{SessionEmail} successfully removed <ProductionModel> from database by [PublicId] async | PID: {ProductionModel}", _sessionEmail, productionPublicId);

        // Broadcast notification to domain groups.
        await domainEventDispatcher.DispatchEventAsync(new DomainEvent(
          _sessionName,
          _receiverTypes,
          _sendDate,
          _entityType,
          productionPublicId,
          stringLocalizer["EntityDeleteNotification", stringLocalizer["EntityTypeProduction"], productionPublicId]
        ), cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method RemoveProductionByPublicIdAsync(string) | PID: {ProductionPublicId}", _typeGetter(e), productionPublicId);
        throw;
      }
    }

    // Http Get methods.
    // Single results.
    public async Task<ProductionGetDto> GetProductionByPublicIdAsync(string productionPublicId, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProductionModel> from database if found and map to new <ProductionGetDto>, otherwise throw exception.
        return await dataContext.Productions
          .Include(p => p.Organic)
          .Include(p => p.Packaging)
          .Include(p => p.ProcessedOrganic)
          .Include(p => p.ProcessedProduct)
          .Select(p => ProductionMapper.MapProductionModelToGetDto(p))
          .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, productionPublicId), cancellationToken)
            ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeProduction"], productionPublicId]);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetProductionByPublicIdAsync(string) | PID: {ProductionPublicId}", _typeGetter(e), productionPublicId);
        throw;
      }
    }
    // List results.
    public async Task<List<ProductionGetDto>> GetAllProductionsAsync(CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve all <ProductionModel> from database and map to new <ProductionGetDto> list.
        return await dataContext.Productions
          .Include(p => p.Organic)
          .Include(p => p.Packaging)
          .Include(p => p.ProcessedOrganic)
          .Include(p => p.ProcessedProduct)
          .Select(p => ProductionMapper.MapProductionModelToGetDto(p))
          .ToListAsync(cancellationToken);
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method GetAllProductionsAsync()", _typeGetter(e));
        throw;
      }
    }

    // Helper methods.
    private async Task<ProductionModel> GetProductionModelByPublicIdAsync(string productionPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <ProductionModel> from database if found, otherwise throw exception.
      ProductionModel productionModel = await dataContext.Productions
        .Include(o => o.Organic)
        .Include(o => o.Packaging)
        .Include(o => o.ProcessedOrganic)
        .Include(o => o.ProcessedProduct)
        .SingleOrDefaultAsync(o => EF.Functions.Like(o.PublicId, productionPublicId), cancellationToken)
          ?? throw new DataNotFoundException(stringLocalizer["DataNotFoundException", stringLocalizer["EntityTypeProduction"], productionPublicId]);

      return productionModel;
    }

    private async Task AssignProcessedOrganicByPublicIdAsync(string organicPublicId, ProductionModel productionModel, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <OrganicModel> from database if found.
        OrganicModel organicModel = await organicGetterService.GetOrganicModelByPublicIdAsync(organicPublicId, cancellationToken);

        // Assign {productionModel} [ProcessedOrganic] values.
        productionModel.ProcessedOrganicId = organicModel.Id;
        productionModel.ProcessedOrganic = organicModel;
      }
      catch
      {
        // Re-throw exception to method caller.
        throw;
      }
    }

    private async Task AssignProcessedProductByPublicIdAsync(string productPublicId, ProductionModel productionModel, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <ProductModel> from database if found.
        ProductModel productModel = await productGetterService.GetProductModelByPublicIdAsync(productPublicId, cancellationToken);

        // Assign {productionModel} [ProcessedProduct] values.
        productionModel.ProcessedProductId = productModel.Id;
        productionModel.ProcessedProduct = productModel;
      }
      catch
      {
        // Re-throw exception to method caller.
        throw;
      }
    }
  }
}
